
use kbpdb

sp_help network

sp_help station

select distinct memstatus from network


EXEC sp_rename 'dbo.Network.Networkid', 'Id', 'COLUMN';
EXEC sp_rename 'dbo.Network.NetworkName', 'Name', 'COLUMN';
EXEC sp_rename 'dbo.Network.Rep1', 'RepresentativeName1', 'COLUMN';
EXEC sp_rename 'dbo.Network.Rep2', 'RepresentativeName2', 'COLUMN';
EXEC sp_rename 'dbo.Network.RepPos1', 'RepresentativePosition1', 'COLUMN';
EXEC sp_rename 'dbo.Network.RepPos2', 'RepresentativePosition2', 'COLUMN';
EXEC sp_rename 'dbo.Network.VicePres', 'VicePresident', 'COLUMN';


SELECT 
    'ALTER TABLE ' + QUOTENAME(s.name) + '.' + QUOTENAME(t.name) +
    ' ALTER COLUMN ' + QUOTENAME(c.name) + ' nvarchar(' + 
    CASE WHEN c.max_length = -1 THEN 'max' ELSE CAST(c.max_length AS varchar) END + ') ' +
    CASE WHEN c.is_nullable = 1 THEN 'NULL' ELSE 'NOT NULL' END + ';'
FROM sys.columns c
JOIN sys.tables t ON c.object_id = t.object_id
JOIN sys.schemas s ON t.schema_id = s.schema_id
JOIN sys.types ty ON c.user_type_id = ty.user_type_id
WHERE ty.name = 'char';


sp_help network
ALTER TABLE network DROP CONSTRAINT PK_network
DROP INDEX PK_network on NETWORK
ALTER TABLE network
ADD CONSTRAINT PK_Network_Id PRIMARY KEY CLUSTERED (Id);
select * from network

UPDATE network SET
    Name = RTRIM(Name),
    address1 = RTRIM(address1),
    address2 = RTRIM(address2),
    phone1 = rtrim(phone1),
    phone2 = rtrim(phone2),
    fax = rtrim(fax),
    email1 = rtrim(email1),
    email2 = rtrim(email2),
    RepresentativeName1 = rtrim(RepresentativeName1),
    RepresentativeName2 = rtrim(RepresentativeName2),
    RepresentativePosition1 = rtrim(RepresentativePosition1),
    RepresentativePosition2 = rtrim(RepresentativePosition2),
    memstatus = rtrim(memstatus),
    class = rtrim(class),
    president = rtrim(president),
    VicePresident = rtrim(vicepresident),
    chairman = rtrim(chairman)

UPDATE station SET
    address = RTRIM(address),
    area = RTRIM(area),
    callsign = RTRIM(callsign),
    city = RTRIM(city),
    freq = RTRIM(freq),
    manager = RTRIM(manager),
    phone = RTRIM(phone),
    power = RTRIM(power),
    province = RTRIM(province),
    region = RTRIM(region)

    
DBCC CHECKIDENT ('network', RESEED, 245);

SELECT *
    
FROM 
    sys.objects o
INNER JOIN 
    sys.sql_expression_dependencies sed ON o.object_id = sed.referencing_id
INNER JOIN 
    sys.columns c ON sed.referenced_id = c.object_id AND sed.referenced_minor_id = c.column_id
WHERE 
    sed.referenced_id = OBJECT_ID('dbo.network') -- Put your table here
    AND c.name = 'networkid';                     -- Put your column here
