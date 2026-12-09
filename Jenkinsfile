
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
                sh '''
                    dotnet restore KaijuCatalogWeb/KaijuCatalogWeb.csproj
                    dotnet restore KaijuCatalog.Tests/KaijuCatalog.Tests.csproj
                    dotnet restore KaijuCatalog.FunctionalTests/KaijuCatalog.FunctionalTests.csproj
                '''
            }
        }

        stage('Build') {
            steps {
                sh '''
                    dotnet build KaijuCatalogWeb/KaijuCatalogWeb.csproj --configuration Release --no-restore
                    dotnet build KaijuCatalog.Tests/KaijuCatalog.Tests.csproj --configuration Release --no-restore
                    dotnet build KaijuCatalog.FunctionalTests/KaijuCatalog.FunctionalTests.csproj --configuration Release --no-restore
                '''
            }
        }

        stage('Unit Tests') {
            steps {
                sh '''
                    dotnet test KaijuCatalog.Tests/KaijuCatalog.Tests.csproj \
                        --configuration Release \
                        --no-build \
                        --logger "console;verbosity=normal"
                '''
            }
        }

        stage('Functional Tests - Selenium') {
            steps {
                sh '''
                    set -e

                    export ASPNETCORE_ENVIRONMENT=Development
                    export ConnectionStrings__KaijuDatabase="Data Source=functional-tests.db"

                    rm -f KaijuCatalogWeb/functional-tests.db

                    cd KaijuCatalogWeb

                    nohup dotnet bin/Release/net9.0/KaijuCatalogWeb.dll \
                        --urls http://127.0.0.1:5085 \
                        > app.log 2>&1 < /dev/null &

                    APP_PID=$!
                    trap 'kill "$APP_PID" 2>/dev/null || true' EXIT

                    echo "Esperando que la aplicación web inicie..."

                    for i in $(seq 1 30); do
                        if curl -fsS http://127.0.0.1:5085/ > /dev/null; then
                            echo "Aplicación disponible."
                            break
                        fi

                        if [ "$i" -eq 30 ]; then
                            echo "La aplicación no inició."
                            cat app.log
                            exit 1
                        fi

                        sleep 2
                    done

                    cd ..

                    dotnet test \
                        KaijuCatalog.FunctionalTests/KaijuCatalog.FunctionalTests.csproj \
                        --configuration Release \
                        --no-build \
                        --logger "console;verbosity=normal"
                '''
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
