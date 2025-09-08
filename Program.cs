--  criar banco de dados
CREATE DATABASE Loja;
GO
USE Loja;
GO

-- criar tabelas
CREATE TABLE Clientes (
    IdCliente INT PRIMARY KEY IDENTITY(1,1),
    Nome NVARCHAR(100),
    Cidade NVARCHAR(100)
);

CREATE TABLE Pedidos (
    IdPedido INT PRIMARY KEY IDENTITY(1,1),
    IdCliente INT,
    DataPedido DATE,
    Valor DECIMAL(10,2),
    FOREIGN KEY (IdCliente) REFERENCES Clientes(IdCliente)
);

-- popular Clientes
INSERT INTO Clientes (Nome, Cidade) VALUES
('Ana Silva', 'Rio de Janeiro'),
('Bruno Costa', 'São Paulo'),
('Carla Souza', 'Belo Horizonte'),
('Diego Fernandes', 'Curitiba'),
('Eduarda Lima', 'Rio de Janeiro'),
('Felipe Alves', 'Porto Alegre'),
('Gabriela Rocha', 'Recife'),
('Henrique Gomes', 'São Paulo'),
('Isabela Martins', 'Salvador'),
('João Pereira', 'Fortaleza');

-- popular Pedidos
INSERT INTO Pedidos (IdCliente, DataPedido, Valor) VALUES
(1, '2025-01-10', 250.00),
(1, '2025-02-15', 180.00),
(2, '2024-11-20', 500.00),
(2, '2025-03-05', 300.00),
(3, '2025-05-22', 150.00),
(3, '2025-06-01', 200.00),
(3, '2025-06-15', 350.00),
(3, '2025-07-01', 100.00),
(4, '2023-12-10', 400.00),
(5, '2025-01-30', 600.00),
(6, '2025-03-12', 120.00),
(6, '2025-03-25', 220.00),
(7, '2025-04-05', 330.00),
(7, '2025-06-18', 270.00),
(7, '2025-07-22', 400.00),
(8, '2025-08-15', 700.00),
(8, '2025-08-20', 500.00),
(9, '2025-09-01', 900.00);
-- João (IdCliente=10) não tem pedidos

-- ============================
-- CONSULTAS
-- ============================

-- todos os clientes
SELECT Nome FROM Clientes;

-- clientes que não moram no Rio de Janeiro
SELECT Nome, Cidade 
FROM Clientes
WHERE Cidade <> 'Rio de Janeiro';

-- pedidos ordenados por valor (maior p/ menor)
SELECT * 
FROM Pedidos
ORDER BY Valor DESC;

-- pedidos feitos em 2025
SELECT * 
FROM Pedidos
WHERE YEAR(DataPedido) = 2025;

-- nome do cliente + quantidade de pedidos
SELECT c.Nome, COUNT(p.IdPedido) AS QuantidadePedidos
FROM Clientes c
LEFT JOIN Pedidos p ON c.IdCliente = p.IdCliente
GROUP BY c.Nome;

-- valor total gasto por cliente
SELECT c.Nome, SUM(p.Valor) AS TotalGasto
FROM Clientes c
JOIN Pedidos p ON c.IdCliente = p.IdCliente
GROUP BY c.Nome;

-- clientes sem nenhum pedido
SELECT c.Nome
FROM Clientes c
LEFT JOIN Pedidos p ON c.IdCliente = p.IdCliente
WHERE p.IdPedido IS NULL;

-- clientes e valor do maior pedido
SELECT c.Nome, MAX(p.Valor) AS MaiorPedido
FROM Clientes c
JOIN Pedidos p ON c.IdCliente = p.IdCliente
GROUP BY c.Nome;

-- média dos pedidos (apenas clientes com + de 3 pedidos)
SELECT c.Nome, AVG(p.Valor) AS MediaPedidos
FROM Clientes c
JOIN Pedidos p ON c.IdCliente = p.IdCliente
GROUP BY c.Nome
HAVING COUNT(p.IdPedido) > 3;

-- clientes com pedidos acima da média geral
SELECT DISTINCT c.Nome, p.Valor
FROM Clientes c
JOIN Pedidos p ON c.IdCliente = p.IdCliente
WHERE p.Valor > (SELECT AVG(Valor) FROM Pedidos);

-- top 5 clientes que mais gastaram
SELECT TOP 5 c.Nome, SUM(p.Valor) AS TotalGasto
FROM Clientes c
JOIN Pedidos p ON c.IdCliente = p.IdCliente
GROUP BY c.Nome
ORDER BY TotalGasto DESC;

-- numero de pedidos por cidade (apenas cidades com mais de 2 pedidos)
SELECT c.Cidade, COUNT(p.IdPedido) AS TotalPedidos
FROM Clientes c
JOIN Pedidos p ON c.IdCliente = p.IdCliente
GROUP BY c.Cidade
HAVING COUNT(p.IdPedido) > 2;
