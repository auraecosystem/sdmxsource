pipeline {
  agent any
  stages {
    stage('Build') {
        
      steps {
        dir(path: 'build') {
          script {
            bat 'del *.nupkg'
            bat 'del *.zip'
          }
        } 

        script {
          final slns = findFiles(glob: '*.sln');

          for (i=0;i<slns.length ; i++)
          {
            bat "\"${nugetExe}\" restore ${slns[i]}"
          }
        }

        script {
          bat "\"${tool name:'MSBuild v15', type:'msbuild'}/msbuild.exe\" /t:Build /p:Configuration=Release build.proj"
        }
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
