USE Lab10;
GO

SELECT o.Id, o.custname, o.orderdate, o.total,
       SUM(l.itemquant * l.itemprice) AS LineTotal,
       CASE WHEN COUNT(l.id) > 0
                  AND o.total = SUM(l.itemquant * l.itemprice)
            THEN 'OK' ELSE 'CHECK' END AS TotalCheck
FROM dbo.bookorder AS o
LEFT JOIN dbo.orderline AS l ON l.orderid = o.Id
GROUP BY o.Id, o.custname, o.orderdate, o.total
ORDER BY o.Id DESC;

SELECT b.Id, b.title, b.bookquantity AS Remaining, COALESCE(s.UnitsSold, 0) AS UnitsSold
FROM dbo.book AS b
OUTER APPLY (
    SELECT SUM(l.itemquant) AS UnitsSold FROM dbo.orderline AS l WHERE l.itemname = b.title
) AS s
ORDER BY b.Id;

SELECT l.* FROM dbo.orderline AS l
LEFT JOIN dbo.bookorder AS o ON o.Id = l.orderid
WHERE o.Id IS NULL OR l.itemquant <= 0 OR l.itemprice < 0;

SELECT Id, title, bookquantity FROM dbo.book WHERE bookquantity < 0;
