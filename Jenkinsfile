
pipeline {
    agent any

    options {
        timestamps()
    }

    stages {
        stage('Checkout') {
            steps {
                checkout scm
            }
        }

        stage('SonarQube Begin') {
            steps {
                script {
                    env.SONAR_SCANNER_HOME = tool 'SonarScanner for .NET'
                }

                withSonarQubeEnv('SonarQube') {
                    sh """
                        dotnet '${env.SONAR_SCANNER_HOME}/SonarScanner.MSBuild.dll' begin /k:KaijuCatalog /d:sonar.host.url=\$SONAR_HOST_URL /d:sonar.token=\$SONAR_AUTH_TOKEN
                    """
                }
            }
        }

        stage('Restore') {
            steps {
                sh 'dotnet restore KaijuCatalog.Tests/KaijuCatalog.Tests.csproj'
            }
        }

        stage('Build') {
            steps {
                sh 'dotnet build KaijuCatalog.Tests/KaijuCatalog.Tests.csproj --configuration Release --no-restore'
            }
        }

        stage('Unit Tests') {
            steps {
                sh 'dotnet test KaijuCatalog.Tests/KaijuCatalog.Tests.csproj --configuration Release --no-build --logger "console;verbosity=normal"'
            }
        }

        stage('SonarQube End') {
            steps {
                withSonarQubeEnv('SonarQube') {
                    sh """
                        dotnet '${env.SONAR_SCANNER_HOME}/SonarScanner.MSBuild.dll' end /d:sonar.token=\$SONAR_AUTH_TOKEN
                    """
                }
            }
        }
    }
}
