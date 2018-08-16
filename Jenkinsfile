#!groovy
@Library('dotnetutils') _

pipeline {
  agent any
  stages {
    stage('Build') {
        
      steps {
        dotNetBuild nugetExe: "${nugetExe}", nugetLocal: "${nugetLocal}", target: 'Build', configuration:'Release'
      }
    }
    stage('Archive') {
      when {
        branch 'release/*'
      }
      steps {
        script {
          
          bat "\"${tool name:'Default', type:'git'}\" build\\source.zip HEAD"

          dir('build') {
            archiveArtifacts(artifacts: '*.nupkg', onlyIfSuccessful: true)
            archiveArtifacts(artifacts: '*.zip', onlyIfSuccessful: true)
          }
        }

      }
    }
    stage('Results') {
      when {
        not { branch 'SDMXRI-*' }
      }

      steps {
        dir(path: 'build') {
          script {
            echo "Current folder :" + pwd();
            bat 'dir /b *.symbols.nupkg'; 
            final n = findFiles(glob: '*.symbols.nupkg');
            echo "Found nupkg ${n.length}"
            for (i=0;i<n.length ; i++)
            {
              echo "Copy ${n[i]} to \"${nugetLocal}\""
              bat "\"${nugetExe}\" add ${n[i]} -Source \"${nugetLocal}\""
            }
          }

        }

      }
    }
  }
}
