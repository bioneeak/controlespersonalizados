-- phpMyAdmin SQL Dump
-- version 5.2.0
-- https://www.phpmyadmin.net/
--
-- Host: 127.0.0.1
-- Tempo de geração: 25-Out-2023 às 19:10
-- Versão do servidor: 10.4.27-MariaDB
-- versão do PHP: 8.0.25

SET SQL_MODE = "NO_AUTO_VALUE_ON_ZERO";
START TRANSACTION;
SET time_zone = "+00:00";


/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8mb4 */;

--
-- Banco de dados: `personalizados`
--
CREATE DATABASE IF NOT EXISTS `personalizados` DEFAULT CHARACTER SET utf8 COLLATE utf8_general_ci;
USE `personalizados`;

-- --------------------------------------------------------

--
-- Estrutura da tabela `cliente`
--

CREATE TABLE `cliente` (
  `cod_cliente` int(4) NOT NULL,
  `nome_cliente` varchar(40) NOT NULL,
  `sexo` char(1) NOT NULL,
  `data_nasc` date NOT NULL,
  `estado_civil` varchar(30) NOT NULL,
  `cpf` char(14) NOT NULL,
  `rg` varchar(12) NOT NULL,
  `email` varchar(40) NOT NULL,
  `telefone` char(14) NOT NULL,
  `endereco` varchar(40) NOT NULL,
  `complemento` varchar(40) DEFAULT NULL,
  `numero` int(5) NOT NULL,
  `bairro` varchar(50) NOT NULL,
  `cidade` varchar(40) NOT NULL,
  `estado` char(2) NOT NULL,
  `cep` char(9) NOT NULL,
  `data_cadastro` date NOT NULL,
  `status` bit(1) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8 COLLATE=utf8_general_ci;

--
-- Extraindo dados da tabela `cliente`
--

INSERT INTO `cliente` (`cod_cliente`, `nome_cliente`, `sexo`, `data_nasc`, `estado_civil`, `cpf`, `rg`, `email`, `telefone`, `endereco`, `complemento`, `numero`, `bairro`, `cidade`, `estado`, `cep`, `data_cadastro`, `status`) VALUES
(1, 'Santo Antônio de Nôbrega', 'M', '1979-07-24', 'Solteiro(a)', '143-561-436/14', '14.361.436-1', 'santonobrega.ant@gmail.com', '(52)65342-6342', 'santonobrega.ant@gmail.com', 'de frente a praça', 21, 'Quinta Gilda', 'Pindamonhangaba', 'SP', '16341-534', '2023-10-22', b'1'),
(2, 'Priscila Lívia Figueredo', 'F', '2002-04-12', 'Solteiro(a)', '451-346-143/61', '11.461.461-4', 'prisfiguredo@gmail.com', '(12)12643-2643', 'Rua dos Falcões', '', 557, 'Parque Chapadão', 'Piracicaba', 'SP', '32624-324', '2023-10-25', b'1'),
(3, 'Fátima Raquel Pereira', 'F', '2003-02-22', 'Solteiro(a)', '231-412-351/23', '12.351.235-1', 'fatimaperr@yahoo.com.br', '(54)31531-5231', 'fatimaperr@yahoo.com.br', '', 347, 'Jardim Itabera', 'Indaiatuba', 'SP', '54315-231', '2023-10-25', b'1'),
(4, 'Erick Gabriel Pires', 'M', '2004-01-24', 'Solteiro(a)', '213-512-351/23', '12.351.235-1', 'erickpiresg@hotmail.com', '(26)43219-9991', 'Rua Alameda Henriqueta Francisca Furlan', '', 495, 'Monte Alegre', 'Piracicaba', 'SP', '31523-532', '2023-10-25', b'1'),
(5, 'Juliana Manuela Lara Rocha', 'M', '2004-06-19', 'Solteiro(a)', '124-624-624/36', '24.352.462-4', 'julianamanuelarocha@likaleal.com.br', '(64)32643-2632', 'julianamanuelarocha@likaleal.com.br', '', 415, 'Jardim Sol Nascente', 'Piracicaba', 'SP', '25324-532', '2023-10-25', b'0'),
(6, 'Carlos Danilo Matheus da Costa', 'M', '2004-04-14', 'Solteiro(a)', '942-863-608/81', '15.908.382-5', 'carlosdanilodacosta@timbrasil.com.br', '(75)43753-6745', 'carlosdanilodacosta@timbrasil.com.br', '', 928, 'Jardim Sol Nascente', 'Limeira', 'SP', '54325-432', '2023-10-25', b'1'),
(7, 'Marcos Joaquim Levi Viana', 'M', '2004-06-09', 'Casado(a)', '202-447-335/89', '14.833.831-8', 'marcosjoaquimviana@fitttransportes.com.b', '(26)42643-2642', 'marcosjoaquimviana@fitttransportes.com.b', '', 151, 'Campestre', 'Indaiatuba', 'SP', '26436-431', '2023-10-25', b'1'),
(8, 'Bernardo Calebe Thomas da Rocha', 'M', '2004-02-07', 'Solteiro(a)', '423-623-462/34', '12.351.235-1', 'bernardo_darocha@eptv.com.br', '(43)26432-6432', 'Rua Madame Curi', '', 347, 'Vila Rezende', 'Piracicaba', 'SP', '51515-431', '2023-10-25', b'1'),
(9, 'Bento Noah Rodrigues', 'M', '2005-09-02', 'Solteiro(a)', '435-634-623/42', '23.462.346-2', 'bento-rodrigues83@statusseguros.com.br', '(72)75275-2752', 'bento-rodrigues83@statusseguros.com.br', '', 13, 'Monte Líbano', 'Americana', 'SP', '53214-321', '2023-10-25', b'1'),
(10, 'José Mário Bernardes', 'M', '2004-05-27', 'Solteiro(a)', '257-457-245/72', '27.257.257-2', 'josemariobernardes@naressi.com.br', '(27)54275-2752', 'Rua Justo Moreti', '', 245, 'Jardim Algodoal', 'Piracicaba', 'SP', '63426-432', '2023-10-25', b'1');

-- --------------------------------------------------------

--
-- Estrutura da tabela `funcionario`
--

CREATE TABLE `funcionario` (
  `cod_func` int(3) NOT NULL,
  `cod_setor` int(2) DEFAULT NULL,
  `nome_func` varchar(50) NOT NULL,
  `sexo` char(1) NOT NULL,
  `data_nasc` date NOT NULL,
  `estado_civil` varchar(30) NOT NULL,
  `cpf` char(14) NOT NULL,
  `rg` varchar(12) NOT NULL,
  `salario` decimal(6,2) DEFAULT NULL,
  `email` varchar(40) NOT NULL,
  `telefone` char(14) NOT NULL,
  `endereco` varchar(40) NOT NULL,
  `complemento` varchar(40) DEFAULT NULL,
  `numero` int(5) NOT NULL,
  `bairro` varchar(50) NOT NULL,
  `cidade` varchar(40) NOT NULL,
  `estado` char(2) NOT NULL,
  `cep` char(9) NOT NULL,
  `data_cadastro` date NOT NULL,
  `data_admissao` date NOT NULL,
  `data_demissao` date DEFAULT NULL,
  `status` bit(1) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8 COLLATE=utf8_general_ci;

--
-- Extraindo dados da tabela `funcionario`
--

INSERT INTO `funcionario` (`cod_func`, `cod_setor`, `nome_func`, `sexo`, `data_nasc`, `estado_civil`, `cpf`, `rg`, `salario`, `email`, `telefone`, `endereco`, `complemento`, `numero`, `bairro`, `cidade`, `estado`, `cep`, `data_cadastro`, `data_admissao`, `data_demissao`, `status`) VALUES
(1, 1, 'Pedro Claudio Gomes Pavan Dos Santos', 'M', '2005-02-03', 'Solteiro(a)', '245-624-624/56', '31.535.146-5', '1400.00', 'pedroclaudio@gmail.com', '(41)36524-6123', 'Rua Doutor Nogueira', '', 199, 'Santa Fé', 'Piracicaba', 'SP', '23462-436', '2023-10-22', '2023-10-22', '0001-01-01', b'0'),
(2, 4, 'Isabela Cristiane Nunes', 'F', '1996-02-19', 'Solteiro(a)', '135-134-514/36', '13.461.346-1', '1800.00', 'iscrisnunes@gmail.com', '(62)52572-7257', 'Rua Sebastião Delgado', '', 289, 'Vila Pacaembu', 'Piracicaba', 'SP', '24362-462', '2023-10-25', '2023-10-21', '0001-01-01', b'1'),
(3, 3, 'Felipe Leandro Mateus', 'M', '1996-05-02', 'Casado(a)', '234-624-626/23', '23.462.346-2', '2000.00', 'felleandro@gmail.com', '(45)62436-2346', 'Avenida Euclides Figueredo', '', 561, 'Santa Teresinha', 'Piracicaba', 'SP', '26423-462', '2023-10-25', '2023-10-25', '0001-01-01', b'1'),
(4, 1, 'Louise Caroline da Mota', 'M', '1997-09-22', 'Solteiro(a)', '123-513-251/35', '13.251.325-1', '1800.00', 'louisecarolmota@hotmail.com', '(24)62436-2346', 'Avenida Ribeirão Preto', '', 922, 'Parque São Jorge', 'Limeira', 'SP', '34623-462', '2023-10-25', '2023-10-25', '0001-01-01', b'1'),
(5, 1, 'Hadassa Moraes', 'F', '2001-05-07', 'Solteiro(a)', '262-546-247/62', '25.725.724-5', '1840.00', 'hadsssm@yahoo.com.br', '(25)34652-3462', 'Rua Manoel Ribeiro de Magalhães', '', 447, 'Jardim Caxambu', 'Piracicaba', 'SP', '24624-623', '2023-10-25', '2023-10-25', '0001-01-01', b'1'),
(6, 4, 'Laís Ester Ramos', 'F', '1999-06-20', 'Divorciado(a)', '413-461-346/14', '25.762.457-6', '1600.00', 'laisramos@gmail.com', '(62)34623-4624', 'Rua Álvaro Correa Alves', '', 99, 'Santa Teresinha', 'Piracicaba', 'SP', '42646-243', '2023-10-25', '2023-10-25', '0001-01-01', b'1'),
(7, 5, 'Simone Helena Alice de Paula', 'M', '1989-09-01', 'Casado(a)', '346-234-623/46', '12.346.234-6', '3200.00', 'simonepaula@hotmail.com', '(32)56234-6234', 'Rua Sebastião Ferraz Barros', '', 408, 'Jardim Itapuã', 'Limeira', 'SP', '26246-246', '2023-10-25', '2023-10-25', '0001-01-01', b'1'),
(8, 2, 'Cauã Otávio Jesus', 'M', '1995-06-02', 'Solteiro(a)', '234-623-462/43', '62.436.234-2', '2000.00', 'jesustavio@gmail.com', '(24)62462-4246', 'Rua Osvaldo Perina', '', 377, 'Santo Antônio', 'Piracicaba', 'SP', '45346-143', '2023-10-25', '2023-10-25', '0001-01-01', b'1'),
(9, 1, 'Catarina Giovanna', 'M', '1998-10-15', 'Solteiro(a)', '234-634-643/63', '34.626.234-6', '1800.00', 'catargiovanna@gmail.com', '(26)45725-7257', 'Rua Ernesto Papini', '', 668, 'Nova Piracicaba', 'Americana', 'SP', '35357-357', '2023-10-25', '2023-10-25', '0001-01-01', b'1'),
(10, 4, 'VInícius Castanha Nunes', 'M', '2002-10-25', 'Solteiro(a)', '252-547-245/72', '52.724.572-5', '1900.00', 'castanhacaju@hotmail.com', '(23)62346-2346', 'Rua Gerimundo Alves', '', 234, 'Vila Rezende', 'Piracicaba', 'SP', '24362-346', '2023-10-25', '2023-10-25', '0001-01-01', b'1');

-- --------------------------------------------------------

--
-- Estrutura da tabela `marca`
--

CREATE TABLE `marca` (
  `cod_marca` int(2) NOT NULL,
  `nome_marca` varchar(30) NOT NULL,
  `data_cadastro` date NOT NULL,
  `status` bit(1) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8 COLLATE=utf8_general_ci;

--
-- Extraindo dados da tabela `marca`
--

INSERT INTO `marca` (`cod_marca`, `nome_marca`, `data_cadastro`, `status`) VALUES
(1, '', '2023-10-22', b'0'),
(2, 'Xbox', '2023-10-22', b'0'),
(3, 'Playstation', '2023-10-22', b'1'),
(4, 'Xbox', '2023-10-23', b'1');

-- --------------------------------------------------------

--
-- Estrutura da tabela `modelo`
--

CREATE TABLE `modelo` (
  `cod_modelo` int(3) NOT NULL,
  `nome_modelo` varchar(30) NOT NULL,
  `data_cadastro` date NOT NULL,
  `status` bit(1) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8 COLLATE=utf8_general_ci;

--
-- Extraindo dados da tabela `modelo`
--

INSERT INTO `modelo` (`cod_modelo`, `nome_modelo`, `data_cadastro`, `status`) VALUES
(1, 'Ad-bm7-94787', '2023-10-23', b'1'),
(2, 'CFI-ZCT1W', '2023-10-23', b'1'),
(3, 'SO000060PS4', '2023-10-23', b'1'),
(4, 'QAT-00007', '2023-10-23', b'1'),
(5, 'FST-00001', '2023-10-23', b'1');

-- --------------------------------------------------------

--
-- Estrutura da tabela `produto`
--

CREATE TABLE `produto` (
  `cod_produto` int(4) NOT NULL,
  `cod_marca` int(2) DEFAULT NULL,
  `cod_modelo` int(3) DEFAULT NULL,
  `nome_produto` varchar(45) NOT NULL,
  `valor_produto` decimal(6,2) NOT NULL,
  `qntd` int(2) NOT NULL,
  `personalizado` bit(1) NOT NULL,
  `arte` varchar(45) DEFAULT NULL,
  `paddle` bit(1) NOT NULL,
  `cor_paddle` varchar(20) DEFAULT NULL,
  `grip` bit(1) NOT NULL,
  `cor_grip` varchar(20) NOT NULL,
  `data_cadastro` date NOT NULL,
  `status` bit(1) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8 COLLATE=utf8_general_ci;

--
-- Extraindo dados da tabela `produto`
--

INSERT INTO `produto` (`cod_produto`, `cod_marca`, `cod_modelo`, `nome_produto`, `valor_produto`, `qntd`, `personalizado`, `arte`, `paddle`, `cor_paddle`, `grip`, `cor_grip`, `data_cadastro`, `status`) VALUES
(1, 3, 3, 'Controle PS4 The Last of Us', '576.80', 1, b'1', 'The Last of Us', b'0', '', b'0', '', '2023-10-23', b'1'),
(2, 3, 1, 'Controle PS5 Spider Man', '735.00', 1, b'1', 'Spider Man', b'1', 'Vermelho', b'1', 'Azul', '2023-10-23', b'1'),
(3, 4, 4, 'Controle Series Forza Horizon', '700.00', 1, b'1', 'Forza Horizon', b'1', 'Amarelo', b'1', 'Preto', '2023-10-23', b'1'),
(4, 3, 3, 'Controle PS4 Persona 5', '659.20', 2, b'1', 'Persona ', b'1', 'Preto', b'1', 'Vermelho', '2023-10-25', b'1'),
(5, 4, 4, 'Controle Xbox Series Halo 5', '690.00', 1, b'1', 'Halo', b'0', '', b'1', 'Verde', '2023-10-25', b'1'),
(6, 4, 5, 'Controle Xbox One Cyberpunk', '420.00', 1, b'1', 'Cyberpunk', b'1', 'Amarelo', b'1', 'Vermelho', '2023-10-25', b'1'),
(7, 3, 1, 'Controle PS5 Warzone', '700.00', 4, b'1', 'Warzone', b'0', '', b'0', '', '2023-10-25', b'1'),
(8, 4, 4, 'Controle Xbox Series Black Ops 3', '722.80', 1, b'1', 'Black Ops 3', b'0', '', b'0', '', '2023-10-25', b'1'),
(9, 3, 3, 'Controle PS4 Metal Gear Solid V', '690.00', 1, b'1', 'Metal Gear Solid V The Phantom Pain', b'1', 'Vermelho', b'0', '', '2023-10-25', b'1'),
(10, 4, 4, 'Controle Xbox Series Minecraft', '710.00', 1, b'1', 'Minecraft', b'1', 'Marrom', b'1', 'Verde', '2023-10-25', b'1');

-- --------------------------------------------------------

--
-- Estrutura da tabela `setor`
--

CREATE TABLE `setor` (
  `cod_setor` int(2) NOT NULL,
  `nome_setor` varchar(40) NOT NULL,
  `data_cadastro` date NOT NULL,
  `status` bit(1) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8 COLLATE=utf8_general_ci;

--
-- Extraindo dados da tabela `setor`
--

INSERT INTO `setor` (`cod_setor`, `nome_setor`, `data_cadastro`, `status`) VALUES
(1, 'Vendas', '2023-10-22', b'1'),
(2, 'Manutenção', '2023-10-22', b'1'),
(3, 'Montagem', '2023-10-22', b'1'),
(4, 'Assistência', '2023-10-22', b'1'),
(5, 'Gerência', '2023-10-22', b'1'),
(6, ' ', '2023-10-25', b'1');

-- --------------------------------------------------------

--
-- Estrutura da tabela `venda`
--

CREATE TABLE `venda` (
  `cod_venda` int(5) NOT NULL,
  `cod_cliente` int(4) DEFAULT NULL,
  `cod_func` int(3) DEFAULT NULL,
  `valor_total` decimal(6,2) NOT NULL,
  `desconto` decimal(6,2) DEFAULT NULL,
  `metodo_pagamento` varchar(40) NOT NULL,
  `data_venda` date NOT NULL,
  `observacao` varchar(100) DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8 COLLATE=utf8_general_ci;

--
-- Extraindo dados da tabela `venda`
--

INSERT INTO `venda` (`cod_venda`, `cod_cliente`, `cod_func`, `valor_total`, `desconto`, `metodo_pagamento`, `data_venda`, `observacao`) VALUES
(1, 1, 1, '1180.62', '131.18', 'Cartão de Crédito', '2023-10-23', ''),
(2, 2, 4, '1377.00', '153.00', 'Cartão de Crédito', '2023-10-25', ''),
(3, 8, 9, '560.32', '98.88', 'Pix', '2023-10-25', ''),
(4, 7, 4, '1400.00', '0.00', 'Dinheiro', '2023-10-25', ''),
(5, 10, 4, '576.80', '0.00', 'Cartão de Débito', '2023-10-25', ''),
(6, 3, 9, '700.00', '0.00', 'Cartão de Débito', '2023-10-25', ''),
(7, 3, 5, '490.28', '86.52', 'Pix', '2023-10-25', ''),
(8, 9, 4, '690.00', '0.00', 'Cartão de Crédito', '2023-10-25', ''),
(9, 7, 9, '710.00', '0.00', 'Cartão de Débito', '2023-10-25', ''),
(10, 10, 4, '1810.50', '319.50', 'Pix', '2023-10-25', '');

-- --------------------------------------------------------

--
-- Estrutura da tabela `venda_produto`
--

CREATE TABLE `venda_produto` (
  `cod_item` int(5) NOT NULL,
  `preco` decimal(6,2) DEFAULT NULL,
  `qntd` int(3) NOT NULL,
  `cod_venda` int(5) DEFAULT NULL,
  `cod_produto` int(4) DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8 COLLATE=utf8_general_ci;

--
-- Extraindo dados da tabela `venda_produto`
--

INSERT INTO `venda_produto` (`cod_item`, `preco`, `qntd`, `cod_venda`, `cod_produto`) VALUES
(1, '735.00', 1, 1, 2),
(2, '1311.80', 1, 1, 1),
(3, '690.00', 1, 2, 9),
(4, '840.00', 2, 2, 6),
(5, '659.20', 1, 3, 4),
(6, '690.00', 1, 4, 5),
(7, '710.00', 1, 4, 10),
(8, '576.80', 1, 5, 1),
(9, '700.00', 1, 6, 7),
(10, '576.80', 1, 7, 1),
(11, '690.00', 1, 8, 9),
(12, '710.00', 1, 9, 10),
(13, '2130.00', 3, 10, 10);

--
-- Índices para tabelas despejadas
--

--
-- Índices para tabela `cliente`
--
ALTER TABLE `cliente`
  ADD PRIMARY KEY (`cod_cliente`),
  ADD UNIQUE KEY `cpf` (`cpf`);

--
-- Índices para tabela `funcionario`
--
ALTER TABLE `funcionario`
  ADD PRIMARY KEY (`cod_func`),
  ADD UNIQUE KEY `cpf` (`cpf`),
  ADD KEY `cod_setor` (`cod_setor`);

--
-- Índices para tabela `marca`
--
ALTER TABLE `marca`
  ADD PRIMARY KEY (`cod_marca`);

--
-- Índices para tabela `modelo`
--
ALTER TABLE `modelo`
  ADD PRIMARY KEY (`cod_modelo`);

--
-- Índices para tabela `produto`
--
ALTER TABLE `produto`
  ADD PRIMARY KEY (`cod_produto`),
  ADD KEY `cod_marca` (`cod_marca`),
  ADD KEY `cod_modelo` (`cod_modelo`);

--
-- Índices para tabela `setor`
--
ALTER TABLE `setor`
  ADD PRIMARY KEY (`cod_setor`);

--
-- Índices para tabela `venda`
--
ALTER TABLE `venda`
  ADD PRIMARY KEY (`cod_venda`),
  ADD KEY `cod_cliente` (`cod_cliente`),
  ADD KEY `cod_func` (`cod_func`);

--
-- Índices para tabela `venda_produto`
--
ALTER TABLE `venda_produto`
  ADD PRIMARY KEY (`cod_item`),
  ADD KEY `cod_venda` (`cod_venda`),
  ADD KEY `cod_produto` (`cod_produto`);

--
-- AUTO_INCREMENT de tabelas despejadas
--

--
-- AUTO_INCREMENT de tabela `cliente`
--
ALTER TABLE `cliente`
  MODIFY `cod_cliente` int(4) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=11;

--
-- AUTO_INCREMENT de tabela `funcionario`
--
ALTER TABLE `funcionario`
  MODIFY `cod_func` int(3) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=11;

--
-- AUTO_INCREMENT de tabela `marca`
--
ALTER TABLE `marca`
  MODIFY `cod_marca` int(2) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=5;

--
-- AUTO_INCREMENT de tabela `modelo`
--
ALTER TABLE `modelo`
  MODIFY `cod_modelo` int(3) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=6;

--
-- AUTO_INCREMENT de tabela `produto`
--
ALTER TABLE `produto`
  MODIFY `cod_produto` int(4) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=11;

--
-- AUTO_INCREMENT de tabela `setor`
--
ALTER TABLE `setor`
  MODIFY `cod_setor` int(2) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=7;

--
-- AUTO_INCREMENT de tabela `venda`
--
ALTER TABLE `venda`
  MODIFY `cod_venda` int(5) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=11;

--
-- AUTO_INCREMENT de tabela `venda_produto`
--
ALTER TABLE `venda_produto`
  MODIFY `cod_item` int(5) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=14;

--
-- Restrições para despejos de tabelas
--

--
-- Limitadores para a tabela `funcionario`
--
ALTER TABLE `funcionario`
  ADD CONSTRAINT `funcionario_ibfk_1` FOREIGN KEY (`cod_setor`) REFERENCES `setor` (`cod_setor`);

--
-- Limitadores para a tabela `produto`
--
ALTER TABLE `produto`
  ADD CONSTRAINT `produto_ibfk_1` FOREIGN KEY (`cod_marca`) REFERENCES `marca` (`cod_marca`),
  ADD CONSTRAINT `produto_ibfk_2` FOREIGN KEY (`cod_modelo`) REFERENCES `modelo` (`cod_modelo`);

--
-- Limitadores para a tabela `venda`
--
ALTER TABLE `venda`
  ADD CONSTRAINT `venda_ibfk_1` FOREIGN KEY (`cod_cliente`) REFERENCES `cliente` (`cod_cliente`),
  ADD CONSTRAINT `venda_ibfk_2` FOREIGN KEY (`cod_func`) REFERENCES `funcionario` (`cod_func`);

--
-- Limitadores para a tabela `venda_produto`
--
ALTER TABLE `venda_produto`
  ADD CONSTRAINT `venda_produto_ibfk_1` FOREIGN KEY (`cod_venda`) REFERENCES `venda` (`cod_venda`),
  ADD CONSTRAINT `venda_produto_ibfk_2` FOREIGN KEY (`cod_produto`) REFERENCES `produto` (`cod_produto`);
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
