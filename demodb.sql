-- phpMyAdmin SQL Dump
-- version 4.8.5
-- https://www.phpmyadmin.net/
--
-- Хост: localhost
-- Время создания: Ноя 08 2025 г., 06:21
-- Версия сервера: 5.7.25
-- Версия PHP: 7.1.26

SET SQL_MODE = "NO_AUTO_VALUE_ON_ZERO";
SET AUTOCOMMIT = 0;
START TRANSACTION;
SET time_zone = "+00:00";


/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8mb4 */;

--
-- База данных: `demodb`
--

-- --------------------------------------------------------

--
-- Структура таблицы `clients`
--

CREATE TABLE `clients` (
  `id` int(11) NOT NULL,
  `client_name` varchar(255) NOT NULL,
  `phone` varchar(50) NOT NULL,
  `mail` varchar(255) NOT NULL,
  `description` text NOT NULL,
  `image_path` varchar(500) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

--
-- Дамп данных таблицы `clients`
--

INSERT INTO `clients` (`id`, `client_name`, `phone`, `mail`, `description`, `image_path`) VALUES
(1, 'Иван Петров', '+7-912-345-67-89', 'ivan.petrov@mail.ru', 'Постоянный клиент с 2020 года', 'D:\\\\clients\\ivan.jpg'),
(2, 'Мария Сидорова', '+7-923-456-78-90', 'maria.sidorova@gmail.com', 'Корпоративный клиент', 'D:\\\\clients\\maria.jpg'),
(3, 'Алексей Козлов', '+7-934-567-89-01', 'alex.kozlov@yandex.ru', 'Частный предприниматель', 'D:\\\\clients\\alexey.jpg'),
(4, 'Елена Новикова', '+7-945-678-90-12', 'elena.novikova@mail.ru', 'Новый клиент', 'D:\\\\clients\\elena.jpg'),
(5, 'Дмитрий Волков', '+7-956-789-01-23', 'dmitry.volkov@gmail.com', 'VIP клиент', 'D:\\\\clients\\dmitry.jpg');

-- --------------------------------------------------------

--
-- Структура таблицы `orders`
--

CREATE TABLE `orders` (
  `id` int(11) NOT NULL,
  `client_id` int(11) NOT NULL,
  `article` varchar(255) NOT NULL,
  `date` datetime NOT NULL,
  `price` decimal(10,2) NOT NULL,
  `count` int(11) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

--
-- Дамп данных таблицы `orders`
--

INSERT INTO `orders` (`id`, `client_id`, `article`, `date`, `price`, `count`) VALUES
(1, 1, 'Ноутбук Lenovo ThinkPad', '2024-01-15 10:30:00', '75000.00', 1),
(2, 1, 'Мышь беспроводная', '2024-01-15 10:30:00', '2500.00', 1),
(3, 2, 'Смартфон Samsung Galaxy', '2024-01-20 14:15:00', '45000.00', 2),
(4, 2, 'Чехол для смартфона', '2024-01-20 14:15:00', '1500.00', 2),
(5, 3, 'Монитор 27\" Dell', '2024-01-25 09:45:00', '32000.00', 3),
(6, 4, 'Клавиатура механическая', '2024-02-01 16:20:00', '8500.00', 1),
(7, 5, 'Игровой компьютер', '2024-02-05 11:00:00', '125000.00', 1),
(8, 5, 'Игровая мышь', '2024-02-05 11:00:00', '5500.00', 1),
(9, 5, 'Коврик для мыши', '2024-02-05 11:00:00', '1200.00', 1);

--
-- Индексы сохранённых таблиц
--

--
-- Индексы таблицы `clients`
--
ALTER TABLE `clients`
  ADD PRIMARY KEY (`id`),
  ADD KEY `idx_clients_name` (`client_name`);

--
-- Индексы таблицы `orders`
--
ALTER TABLE `orders`
  ADD PRIMARY KEY (`id`),
  ADD KEY `idx_orders_client_id` (`client_id`),
  ADD KEY `idx_orders_article` (`article`);

--
-- AUTO_INCREMENT для сохранённых таблиц
--

--
-- AUTO_INCREMENT для таблицы `clients`
--
ALTER TABLE `clients`
  MODIFY `id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=6;

--
-- AUTO_INCREMENT для таблицы `orders`
--
ALTER TABLE `orders`
  MODIFY `id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=10;

--
-- Ограничения внешнего ключа сохраненных таблиц
--

--
-- Ограничения внешнего ключа таблицы `orders`
--
ALTER TABLE `orders`
  ADD CONSTRAINT `orders_ibfk_1` FOREIGN KEY (`client_id`) REFERENCES `clients` (`id`) ON DELETE CASCADE;
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
