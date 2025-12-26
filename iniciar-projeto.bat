@echo off
echo Iniciando microservicos...
docker-compose up -d --build
echo.
echo Servicos iniciados!
echo API Gateway: http://localhost:5000
echo RabbitMQ: http://localhost:15672
pause
