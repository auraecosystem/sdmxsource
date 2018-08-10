pipeline {
  agent any
  stages {
    stage('Build') {
      agent any
      steps {
        script {
          final slns = findFiles(glob: '*.sln');


          for (i=0;i<slns.length ; i++)
          {
            bat "\"${JENKINS_HOME}/nuget/nuget.exe\" restore ${slns[i]}"
          }
        }

        script {
          bat "\"${tool name:'MSBuild v15', type:'msbuild'}/msbuild.exe\" /t:Build /p:Configuration=Release build.proj"
        }

      }
    }
    stage('Results') {
      steps {
        archiveArtifacts(artifacts: 'build/*.nupkg', onlyIfSuccessful: true)
      }
    }
  }
}