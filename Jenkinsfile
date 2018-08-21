#!groovy
@Library('dotnetutils') _

pipeline {
  agent any
  stages {
    stage('Build') {
      steps {
        dotNetBuild target: 'Build', configuration:'Release'
      } 
    }
    stage('Archive') {
      steps {
        dotNetArchive()
      }
    }
    stage('Results') {
      when {
        not { branch 'SDMXRI-*' }
      }
      steps {
        dotNetResults()
      }
    }
  }
}
