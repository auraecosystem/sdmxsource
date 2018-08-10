pipeline {
  agent any
  stages {
    stage('Build') {
      steps {
        script {
          final slns = findFiles(glob: '*.sln');


          for (i=0;i<slns.length ; i++)
          {
            bat "${nuget} restore ${slns[i]}"
          }


          bat "\"${msbuild}/msbuild.exe\" /t:Build /p:Configuration=Release build.proj"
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