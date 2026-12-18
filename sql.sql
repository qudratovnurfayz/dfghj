--INSERT INTO authors (full_name, birth_year) VALUES
--('Gafur gulom', 1900),
--('hamid olimjon', 2000),
--('said ahmad', 1800);

--INSERT INTO books (title, author_id, price, published_year, isbn) VALUES
--('otgan kunlar', 1, 10000, 1990, '111'),
--('mehrobdan chayon', 1, 37000, 1978, '112'),
--('sariq devni minib', 1, 70000, 1944, '113'),
--('atom odatlar', 2, 60000, 1980, '114'),
--('dasturlash', 2, 90000, 2000, '115'),
--('kod buzar', 3, 100000, 2025, '116');

--UPDATE books
--SET price = price * 1.10
--WHERE price < 50000;
--SELECT id, title, price FROM books ORDER BY id;
--DELETE FROM books WHERE title = 'sariq devni minib';
--SELECT id, title, published_year FROM books ORDER BY id;

--SELECT books.title, authors.full_name
--FROM books
--INNER JOIN authors ON books.author_id = authors.id;

--SELECT authors.full_name, books.title
--FROM authors 
--LEFT JOIN books ON authors.id = books.author_id;

--SELECT authors.full_name, COUNT(books.id), AVG(books.price)
--FROM authors
--INNER JOIN books ON authors.id = books.author_id
--GROUP BY authors.full_name
--HAVING COUNT(books.id) > 2;

--INSERT INTO books (title, author_id, price, published_year, isbn)
--VALUES ('yangi kitob', 1, 50000, 2020, '117');

--CREATE INDEX idx_books_title ON books(title);

--SET enable_seqscan = off;

--EXPLAIN	ANALYZE
--SELECT * FROM books WHERE title = 'kod buzar'


--RESET enable_seqscan;












