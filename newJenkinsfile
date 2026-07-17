#!groovy

pipeline {
  agent {
        kubernetes {
            cloud 'sdmxri_java'
            inheritFrom 'ci-agent'
            defaultContainer 'dotnet10'
        }
    }

  options {
     buildDiscarder(logRotator(artifactDaysToKeepStr: '10', artifactNumToKeepStr: '5', daysToKeepStr: '10', numToKeepStr: '5'))
  }
  parameters {
    string(description: 'date package was build (leave blank for current date)', name: 'buildDate')
    string(description: 'Create tag with the specific version and force version. It overrides the version_inc', name: 'forceVersion')
    choice(name: 'version_inc', choices: ['No', 'Major', 'Minor', 'Patch'], description: 'Select auto-increment change, depends on the last rel- tag . Selecting a value other than No it will update the RI dependencies and update the version (if needed). It uses the minver tool,  https://github.com/adamralph/minver#how-it-works ')
    choice(name: 'pre_release', choices: ['No', 'alpha', 'beta', 'rc'], description: 'Select whether to to add a version suffix (pre-release) and which')
    choice(name: 'build_config', choices: ['Release', 'Debug'], description: 'Select build configuration')
    booleanParam(name: 'build_archive', defaultValue: false, description: 'Check to create the zip archive to be send to CIRCA')
    booleanParam(name: 'test', defaultValue: false, description: 'Run tests')
  }
  environment {
    PROJ='CommonAPI.sln'
    CONFIG="${params.build_config}"
    DEBUG_TYPE="${params.build_config == 'Debug'? 'DebugType=portable': 'Optimize=true'}"
//    DOTNET_CLI_HOME = "/tmp/DOTNET_CLI_HOME"
    BASH_ENV='/.profile'
  }
  tools {
 //   dotnetsdk 'dotnet8'
    nodejs "Latest"
  }
  stages {
    stage ('Clean') {
      steps {
        dotnetClean(project: env.PROJ, configuration: env.CONFIG)
      }
    }
    stage ('Get tools') {
      steps {
        dir ('tools') {
          sh 'chmod +x *.sh'
          sh 'env'
        }
      }
    }
    stage ('Build nuget.config') {
      when {
        expression {return env.NUGET_REPO }
      }
      steps {
        sh './tools/create-nuget-config.sh "$NUGET_REPO"'
      }
    }
    /*
    stage ('Create tag') {
      when {
        expression {return params.forceVersion }
      }
      steps {
        withCredentials([gitUsernamePassword(credentialsId: 'citnet_user_with_token', gitToolName: 'Default')]) {
             sh 'git fetch'
             sh 'git checkout $BRANCH_NAME'
             sh "./tools/tag_n_push.sh a b '${params.forceVersion}'"
         }
      }
    }*/
    stage ('Increment version') {
      when {
        anyOf {
          not {
            equals(actual: params.version_inc, expected: 'No')
          }
          expression {return params.forceVersion }
        }
      }
      steps {
         withCredentials([gitUsernamePassword(credentialsId: 'citnet_user_with_token', gitToolName: 'Default')]) {
             sh 'git fetch'
             sh 'git checkout $BRANCH_NAME'
         }

        script {
          env.OLD_COMMIT=sh(returnStdout: true, script: 'git rev-parse --verify HEAD')
          sh "./tools/update-deps.sh '${params.version_inc}' "
          if (params.forceVersion) {
            env.NEW_VERSION=params.forceVersion
          } else {
            env.NEW_VERSION=sh(returnStdout: true, script: "./tools/get-version.sh '${params.version_inc}' '${params.pre_release}.${currentBuild.number}'").trim()
          }
          sh './tools/update-versions.sh $NEW_VERSION'
          env.NEW_COMMIT=sh(returnStdout: true, script: 'git rev-parse --verify HEAD')
        }
      }
    }

    stage ('Restore') {
      steps {
        dotnetRestore(project: env.PROJ)
      }
    }
    stage('Build') {
      steps {
        dotnetBuild(project: env.PROJ, configuration: env.CONFIG, noRestore: true, propertiesString: env.DEBUG_TYPE)
      }
    }
    stage('Test') {
      when {
          expression {return params.test }
      }
 
      steps {
        dotnetTest(project: env.PROJ, configuration: env.CONFIG, continueOnError:true, noBuild:true, unstableIfErrors: true, logger: "trx")
        mstest testResultsFile:"**/*.trx", keepLongStdio: true
      }
    }
    stage('Push nuget packages') {
      steps {
        dotnetNuGetPush (root: "*/bin/${params.build_config}/*.nupkg", noServiceEndpoint: true, source: env.NUGET_REPO)
        archiveArtifacts(artifacts: "*/bin/${params.build_config}/*.nupkg", onlyIfSuccessful: true)
      }
    }
    stage ('Push changes') {
      when {
        anyOf {
          not {
            equals(actual: params.version_inc, expected: 'No')
          }
          expression {return params.forceVersion }
        }
      }
      steps {
       withCredentials([gitUsernamePassword(credentialsId: 'citnet_user_with_token', gitToolName: 'Default')]) {
          sh './tools/tag_n_push.sh "$OLD_COMMIT" "$NEW_COMMIT" "$NEW_VERSION"'
        }
      }
    }
    stage('build archive') {
      when {
        expression { return params.build_archive }
      }
      steps {
        dir('workdir') {
          deleteDir()
        }
        // TODO copy dependencies to lib
        // needed only for cases were we create a zip file for circa
        sh 'npm install -g markdown-styles'
        sh './tools/create_archive.sh workdir workdir/package'
        archiveArtifacts(artifacts: 'workdir/src.tar.gz', onlyIfSuccessful: true)
        // Remove if package doesn't need create zip files for circa
        script {
          env.VERSION_CUR=sh(returnStdout:true, script: './tools/get-version.sh current').trim();
          if (params.buildDate) {
            env.BUILD_DATE=params.buildDate;
          }
          else {
            env.BUILD_DATE=new Date().format("yyyy-MM-dd", TimeZone.getTimeZone("UTC"));
          }
        }
        dir('workdir') {
          dir('package') {
            zip(zipFile:"../sdmxsource.net_${env.VERSION_CUR}-${env.BUILD_DATE}.zip")
          }
          archiveArtifacts(artifacts: "sdmxsource.net_${env.VERSION_CUR}-${env.BUILD_DATE}.zip", onlyIfSuccessful: true)
        }
      }
    }
  }
}
