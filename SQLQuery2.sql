CREATE DATABASE AmazoomDB;

Create table WarehouseData (
	Xsize int,
	Ysize int,
	WarehouseCapacity int,
	WarehouseFull bit,
	WarehouseID int identity(0,1)
)


insert into WarehouseData 
values (10,10,192,1);

insert into WarehouseData 
values (10,10,192,1);

alter table ItemInventory
add ItemID int identity(1,1);

