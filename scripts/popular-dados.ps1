$apiGateway = "http://localhost:5000"

Write-Host "Popular dados de exemplo..." -ForegroundColor Cyan

# Criar usuarios
Write-Host "Criando usuarios..." -ForegroundColor Yellow
$user1 = Invoke-RestMethod -Uri "$apiGateway/api/users" -Method POST -ContentType "application/json" -Body '{"name":"João Silva","email":"joao.silva@example.com"}'
$user2 = Invoke-RestMethod -Uri "$apiGateway/api/users" -Method POST -ContentType "application/json" -Body '{"name":"Maria Santos","email":"maria.santos@example.com"}'
$user3 = Invoke-RestMethod -Uri "$apiGateway/api/users" -Method POST -ContentType "application/json" -Body '{"name":"Pedro Oliveira","email":"pedro.oliveira@example.com"}'
$user4 = Invoke-RestMethod -Uri "$apiGateway/api/users" -Method POST -ContentType "application/json" -Body '{"name":"Ana Costa","email":"ana.costa@example.com"}'
$user5 = Invoke-RestMethod -Uri "$apiGateway/api/users" -Method POST -ContentType "application/json" -Body '{"name":"Carlos Ferreira","email":"carlos.ferreira@example.com"}'

# Criar produtos
Write-Host "Criando produtos..." -ForegroundColor Yellow
$prod1 = Invoke-RestMethod -Uri "$apiGateway/api/products" -Method POST -ContentType "application/json" -Body '{"name":"Notebook Dell Inspiron 15","description":"Notebook Dell Inspiron 15, Intel Core i5, 8GB RAM, 256GB SSD","price":3500.00,"stock":10}'
$prod2 = Invoke-RestMethod -Uri "$apiGateway/api/products" -Method POST -ContentType "application/json" -Body '{"name":"Smartphone iPhone 15","description":"Apple iPhone 15, 128GB, Tela de 6.1 polegadas","price":5000.00,"stock":5}'
$prod3 = Invoke-RestMethod -Uri "$apiGateway/api/products" -Method POST -ContentType "application/json" -Body '{"name":"Tablet Samsung Galaxy Tab","description":"Tablet Samsung Galaxy Tab S9, 128GB, Tela de 11 polegadas","price":2800.00,"stock":8}'
$prod4 = Invoke-RestMethod -Uri "$apiGateway/api/products" -Method POST -ContentType "application/json" -Body '{"name":"Fone de Ouvido Sony WH-1000XM5","description":"Fone de ouvido Bluetooth com cancelamento de ruído","price":1500.00,"stock":15}'
$prod5 = Invoke-RestMethod -Uri "$apiGateway/api/products" -Method POST -ContentType "application/json" -Body '{"name":"Mouse Logitech MX Master 3","description":"Mouse sem fio ergonômico para produtividade","price":350.00,"stock":20}'
$prod6 = Invoke-RestMethod -Uri "$apiGateway/api/products" -Method POST -ContentType "application/json" -Body '{"name":"Teclado Mecânico Keychron K2","description":"Teclado mecânico sem fio com switches Gateron","price":450.00,"stock":12}'
$prod7 = Invoke-RestMethod -Uri "$apiGateway/api/products" -Method POST -ContentType "application/json" -Body '{"name":"Monitor LG UltraWide 29","description":"Monitor ultrawide 29 polegadas, Full HD, IPS","price":1200.00,"stock":6}'
$prod8 = Invoke-RestMethod -Uri "$apiGateway/api/products" -Method POST -ContentType "application/json" -Body '{"name":"Webcam Logitech C920","description":"Webcam Full HD 1080p com microfone estéreo","price":400.00,"stock":18}'

# Criar pedidos
Write-Host "Criando pedidos..." -ForegroundColor Yellow
$orderBody1 = "{`"userId`":$($user1.id),`"items`":[{`"productId`":$($prod1.id),`"quantity`":1,`"price`":3500.00},{`"productId`":$($prod4.id),`"quantity`":1,`"price`":1500.00}]}"
$order1 = Invoke-RestMethod -Uri "$apiGateway/api/orders" -Method POST -ContentType "application/json" -Body $orderBody1

$orderBody2 = "{`"userId`":$($user2.id),`"items`":[{`"productId`":$($prod2.id),`"quantity`":1,`"price`":5000.00}]}"
$order2 = Invoke-RestMethod -Uri "$apiGateway/api/orders" -Method POST -ContentType "application/json" -Body $orderBody2

$orderBody3 = "{`"userId`":$($user1.id),`"items`":[{`"productId`":$($prod3.id),`"quantity`":2,`"price`":2800.00},{`"productId`":$($prod5.id),`"quantity`":1,`"price`":350.00}]}"
$order3 = Invoke-RestMethod -Uri "$apiGateway/api/orders" -Method POST -ContentType "application/json" -Body $orderBody3

$orderBody4 = "{`"userId`":$($user3.id),`"items`":[{`"productId`":$($prod6.id),`"quantity`":1,`"price`":450.00},{`"productId`":$($prod7.id),`"quantity`":1,`"price`":1200.00},{`"productId`":$($prod8.id),`"quantity`":1,`"price`":400.00}]}"
$order4 = Invoke-RestMethod -Uri "$apiGateway/api/orders" -Method POST -ContentType "application/json" -Body $orderBody4

$orderBody5 = "{`"userId`":$($user4.id),`"items`":[{`"productId`":$($prod5.id),`"quantity`":2,`"price`":350.00}]}"
$order5 = Invoke-RestMethod -Uri "$apiGateway/api/orders" -Method POST -ContentType "application/json" -Body $orderBody5

# Atualizar status
Write-Host "Atualizando status..." -ForegroundColor Yellow
Invoke-RestMethod -Uri "$apiGateway/api/orders/$($order1.id)/status" -Method PATCH -ContentType "application/json" -Body '"Processing"' | Out-Null
Invoke-RestMethod -Uri "$apiGateway/api/orders/$($order2.id)/status" -Method PATCH -ContentType "application/json" -Body '"Shipped"' | Out-Null
Invoke-RestMethod -Uri "$apiGateway/api/orders/$($order3.id)/status" -Method PATCH -ContentType "application/json" -Body '"Delivered"' | Out-Null

Write-Host "Dados populados com sucesso!" -ForegroundColor Green
