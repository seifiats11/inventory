create database Inventorysystem 
use Inventorysystem

create table Users(
UserID		int primary key identity(1,1),
Name		nvarchar(20) ,
Password	nvarchar(max),
Email		nvarchar(50) unique,
Role		nvarchar(20) check(Role in ('Administrator','Stock Clerk'))
);
go

create table Supplier(
SupplierID			int Primary Key identity(1,1),
Name				nvarchar(20), 
Phone				nvarchar(20),
Email				nvarchar(20),
);
alter table Supplier
alter column Email nvarchar(100)
go

create table Product(
ProductID			int Primary Key identity(1,1),
Name				nvarchar(20),
Description			nvarchar(max),
Quantity			int, 
Price				decimal,
SupplierID			int REFERENCES Supplier(SupplierID),
);
go


INSERT INTO Users (Name, Password, Email, Role) VALUES
('Admin', 'admin123', 'admin@inventory.com', 'Administrator'),
('seif', 'seif123', 'seif@company.com', 'Stock Clerk'),
('zeyad', 'zeyad123', 'zeyad@company.com', 'Stock Clerk'),
('mo', 'mo123', 'mo@company.com', 'Administrator');

INSERT INTO Supplier (Name, Phone, Email) VALUES
('Tech Supplies Inc.', '555-0101', 'sales@techsupplies.com'),
('Office Depot Co.', '555-0102', 'orders@officedepot.com'),
('Global Electronics', '555-0103', 'contact@globalelectronics.com'),
('Furniture World', '555-0104', 'info@furnitureworld.com');

INSERT INTO Product (Name, Description, Quantity, Price, SupplierID) VALUES
('Laptop Dell XPS', 'High-performance business laptop with 16GB RAM', 25, 1299.99, 1),
('Wireless Mouse', 'Ergonomic wireless mouse with USB receiver', 150, 29.99, 1),
('Office Chair', 'Comfortable ergonomic office chair with lumbar support', 45, 199.99, 4),
('A4 Printer Paper', 'Premium A4 printing paper, 500 sheets per pack', 200, 24.99, 2),
('Mechanical Keyboard', 'RGB mechanical keyboard with blue switches', 75, 89.99, 3),
('Monitor 24"', '24-inch Full HD LED monitor with HDMI port', 30, 179.99, 3),
('Stapler', 'Heavy-duty office stapler', 100, 12.99, 2),
('Webcam HD', '1080p HD webcam with microphone', 60, 49.99, 1);
 TRUNCATE TABLE Users;