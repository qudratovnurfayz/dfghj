--CREATE TABLE Members (
   -- member_id    INT PRIMARY KEY,
   -- member_name  VARCHAR(100),
   -- member_phone VARCHAR(15)
--);

--CREATE TABLE Authors (
   -- author_id   INT PRIMARY KEY,
   -- author_name VARCHAR(100)
--);

--CREATE TABLE Books (
  -- book_id   INT PRIMARY KEY,
  -- title     VARCHAR(200),
  -- author_id INT REFERENCES Authors(author_id)
--);

--CREATE TABLE Orders (
  -- order_id   INT PRIMARY KEY,
  -- member_id  INT REFERENCES Members(member_id),
  -- order_date DATE
--);

-- CREATE TABLE OrderItems (
  -- order_id INT REFERENCES Orders(order_id),
  -- book_id  INT REFERENCES Books(book_id)
--);


--SELECT table_name
--FROM information_schema.tables
--WHERE table_schema = 'public'
--ORDER BY table_name;

--INSERT INTO Members (member_id, member_name, member_phone) VALUES
--(1, 'Aziz Karimov',    '901234567'),
--(2, 'Dilnoza Aliyeva', '935556677');

--INSERT INTO Authors (author_id, author_name) VALUES
--(1, 'Abdulla Qodiriy'),
--(2, 'Xudoyberdi Toxtaboyev');

--INSERT INTO Books (book_id, title, author_id) VALUES
--(1, 'Otkan kunlar',      1),
--(2, 'Mehrobdan chayon',  1),
--(3, 'Sariq devni minib', 2);

--INSERT INTO Orders (order_id, member_id, order_date) VALUES
--(1, 1, '2026-09-01'),
--(2, 2, '2026-09-03'),
--(3, 1, '2026-09-05');

--INSERT INTO OrderItems (order_id, book_id) VALUES
--(1, 1),
--(1, 2),
--(2, 3),
--(3, 3);



