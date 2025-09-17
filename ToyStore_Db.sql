drop database ToyLoja;

-- Criando o banco de dados
create database ToyLoja;
use ToyLoja;

-- Criando as Tabelas do Banco
create table TbProdutos(
Id int primary key auto_increment,
Nome varchar(40),
Descricao varchar(200),
Preco Decimal(10,2),
ImageUrl varchar(255),
Estoque int
);



insert into TbProdutos(Nome, Descricao, Preco, ImageUrl, Estoque) 
values('Pista Tubarão - HotWhells','Pista de brinquedo HotWhells de tubarão', 150.00, 'imgs/image1.webp', 25);

insert into TbProdutos(Nome, Descricao, Preco, ImageUrl, Estoque) 
values('Boneco MaxStell','Boneco MaxStell - Verde', 90.00, 'imgs/image2.webp', 15);

insert into TbProdutos(Nome, Descricao, Preco, ImageUrl, Estoque) 
values('Lego Ninjago - Samurai Bot','Lego de um robo samurai da linha Ninjago', 259.90, 'imgs/image3.webp', 30);

insert into TbProdutos(Nome, Descricao, Preco, ImageUrl, Estoque) 
values('Carrinho de controle - Batmóvel','Carrinho de controle remoto do batmóvel', 120.90, 'imgs/image4.webp', 15);

insert into TbProdutos(Nome, Descricao, Preco, ImageUrl, Estoque) 
values('Homem-Aranha','Boneco do homem-aranha', 90.00, 'imgs/image5.webp', 35);

insert into TbProdutos(Nome, Descricao, Preco, ImageUrl, Estoque) 
values('Omnitrix','Relógio poderoso Ominitrix com acesso a 3 aliens', 500.00, 'imgs/image6.webp', 1);

select * from tbProdutos;
-- Consultando as Tabelas do Banco --

select * from TbProdutos;
select * from TbPedido;
select * from TbItemPedido;