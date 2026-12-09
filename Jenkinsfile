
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
    }
}
