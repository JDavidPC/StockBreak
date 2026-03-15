USE StockBreakDB;
GO
1.Seleccionar el nombre del producto, el stock actual y el
nombre de la categoría, pero solo de aquellos productos que pertenecen a la
categoría 'Hogar' y tienen un precio mayor a $50.000.

SELECT 
    p.Nombre AS NombreProducto,
    p.StockActual,
    c.Nombre AS NombreCategoria
FROM 
    dbo.Productos p
INNER JOIN 
    dbo.Categorias c ON p.CategoriaId = c.Id
WHERE 
    c.Nombre = 'Hogar' 
    AND p.Precio > 50000;

2. Obtener el promedio de precios de productos por cada
categoría.

SELECT 
    c.Nombre AS NombreCategoria,
    CAST(AVG(p.Precio) AS DECIMAL(18,2)) AS PromedioPrecio
FROM 
    dbo.Categorias c
INNER JOIN 
    dbo.Productos p ON c.Id = p.CategoriaId
GROUP BY 
    c.Nombre;