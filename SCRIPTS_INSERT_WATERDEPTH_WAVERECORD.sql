use aimsdev;
--delete from ME_Components;
delete from Platform_WaveRecords;
delete from Platform_WaterDepths;
delete from Platform_InspectionDataCathodicProtections;
delete from Platform_InspectionDataMarineGrowths;

set identity_insert platform_waverecords on;
INSERT INTO platform_waverecords(id,Description,Year5,Year10,Year100,Year1000,PlatformId) VALUES (1,'Maximum Wave Height - H max',14.000,NULL,24.000,NULL,1),(2,'Maximum Wave Period - T max',7.000,NULL,9.000,NULL,1);
set identity_insert platform_waverecords off;

set identity_insert platform_waterdepths on;

INSERT INTO platform_waterdepths(id,Description,Year5,Year10,Year100,Year1000,PlatformId) VALUES (1,'Lowest Astronomical Tide (LAT)',181.800,NULL,181.800,NULL,1),(2,'Storm Surge',0.400,NULL,0.700,NULL,1),(3,'Highest Astronomical Tide',10.000,NULL,10.000,NULL,1);

set identity_insert platform_waterdepths off;

-- platform_inspectiondatamarinegrowths
set identity_insert platform_inspectiondatamarinegrowths on;

INSERT INTO platform_inspectiondatamarinegrowths(ID,Elevation,AllowableLevel,OC9,OC6,oc3,oc12,InspectionDataID)
VALUES (2,'MSL','Level 1',30.000,30.000,30.000,40.000,1),(3,'(-) 5 ft','Level 1',30.000,30.000,40.000,20.000,1),(4,'(-) 10 ft','Level 1',20.000,20.000,20.000,20.000,1),(5,'(-) 15 ft','Level 1',30.000,30.000,20.000,30.000,1),(6,'(-) 20 ft','Level 1',40.000,20.000,20.000,20.000,1),(7,'(-) 25 ft','Level 1',30.000,30.000,30.000,30.000,1),(8,'(-) 40 ft','Level 1',20.000,20.000,20.000,20.000,1),(9,'(-) 55 ft','Level 1',30.000,20.000,20.000,40.000,1),(10,'(-) 70 ft','Level 1',30.000,40.000,30.000,20.000,1),(11,'(-) 85 ft','Level 1',20.000,40.000,20.000,20.000,1),(12,'(-) 100 ft','Level 1',50.000,50.000,50.000,40.000,1),(13,'(-) 115 ft','Level 1',50.000,50.000,50.000,40.000,1),(14,'(-) 130 ft','Level 1',30.000,50.000,40.000,50.000,1),(15,'(-) 145 ft','Level 1',40.000,50.000,40.000,40.000,1),(16,'(-) 160 ft','Level 1',30.000,40.000,20.000,20.000,1),(17,'(-) 165 ft','Level 1',20.000,20.000,20.000,20.000,1),(18,'(-) 170 ft','Level 1',20.000,20.000,20.000,20.000,1),(19,'(-) 180 ft','Level 1',20.000,20.000,30.000,20.000,1),(20,'(-) 187 ft','Level 1',10.000,10.000,20.000,10.000,1);
set identity_insert platform_inspectiondatamarinegrowths off;

-- platform_inspectiondatacathodicprotections 
set identity_insert platform_inspectiondatacathodicprotections on;

INSERT INTO platform_inspectiondatacathodicprotections(ID,ComponentId,Location,RPReadingMin,RPReadingMax,InspectionDataID)
VALUES (2,'Leg A1','MSL',1000.000,NULL,1),(3,'Leg A1','El. (-) 10 m',996.000,NULL,1),(4,'Leg A1','El. (-) 25 m',908.000,NULL,1),(5,'Leg A1','El. (-) 42 m',891.000,NULL,1),(6,'Leg A1','El. (-) 55 m',866.000,NULL,1),(7,'Leg A2','MSL',941.000,NULL,1),(8,'Leg A2','El. (-) 10 m',957.000,NULL,1),(9,'Leg A2','El. (-) 25 m',935.000,NULL,1),(10,'Leg A2','El. (-) 42 m',893.000,NULL,1),(11,'Leg A2','El. (-) 55 m',866.000,NULL,1),(12,'Leg B1','MSL',1000.000,NULL,1),(13,'Leg B1','El. (-) 10 m',996.000,NULL,1),(14,'Leg B1','El. (-) 25 m',909.000,NULL,1),(15,'Leg B1','El. (-) 42 m',895.000,NULL,1),(16,'Leg B1','El. (-) 55 m',867.000,NULL,1),(17,'Leg B2','MSL',930.000,NULL,1),(18,'Leg B2','El. (-) 10 m',950.000,NULL,1),(19,'Leg B2','El. (-) 25 m',932.000,NULL,1),(20,'Leg B2','El. (-) 42 m',891.000,NULL,1),(21,'Leg B2','El. (-) 55 m',865.000,NULL,1);
set identity_insert platform_inspectiondatacathodicprotections off;



-- platform_inspectiondatawallthicknes
set identity_insert platform_inspectiondatawallthicknes on;

INSERT INTO platform_inspectiondatawallthicknes(ID,ComponentId,Location,Measurement,Position,Nominal,InspectionDataID)
VALUES (2,'Leg B1','1.5 m (mid) 5 ft',31.250,'12 o/c (47.5x1.25)',31.750,1),(3,'Leg B1','10 m (joint) 33 ft',51.450,'12 o/c (49x2)',50.800,1),(4,'Leg B1','Leg B1',25.650,'12 o/c (47x1)',25.400,1),(5,'Leg B1','25 m (joint) 82 ft',51.550,'12 o/c (49x2)',50.800,1),(6,'Leg B1','36 m (mid) 118 ft',25.400,'12 o/c (47x1)',25.400,1),(7,'Leg B1','42 m (joint) 138 ft',51.500,'12 o/c (49x2)',50.800,1),(8,'Leg B1','50 m (mid) 164 ft',25.200,'12 o/c (47x1)',25.400,1),(9,'Leg B1','56 m (joint) 184 ft',50.750,'12 o/c (49x2)',50.800,1);
set identity_insert platform_inspectiondatawallthicknes off;

-- platform_inspectiondataanodesuveries;
set identity_insert platform_inspectiondataanodesuveries on;

INSERT INTO platform_inspectiondataanodesuveries(ID,ComponentId,Location,Condition,PercentDepletion,InspectionDataID)
VALUES (2,'1','Row A2-B2','Depleted',20.000,1),(3,'2','Row A2-B2','Depleted',20.000,1),(4,'3','Row A2-B2','Depleted',20.000,1),(5,'4','Row A2-B2','Depleted',20.000,1),(6,'5','Row A2-B2','Depleted',20.000,1),(7,'6','Row A2-B2','Depleted',20.000,1),(8,'7','Row A2-B2','Depleted',20.000,1),(9,'8','Row A2-B2','Depleted',20.000,1),(10,'9','Row A2-B2','Depleted',20.000,1),(11,'10','Row A2-B2','Depleted',20.000,1),(12,'11','Row A2-B2','Depleted',20.000,1),(13,'12','Row A2-B2','Depleted',20.000,1),(14,'13','Row A2-B2','Depleted',20.000,1),(15,'14','Row A2-B2','Depleted',20.000,1),(16,'15','Row B1-B2','Depleted',20.000,1),(17,'16','Row B1-B2','Depleted',20.000,1),(18,'17','Row B1-B2','Depleted',20.000,1),(19,'18','Row B1-B2','Depleted',20.000,1),(20,'19','Row B1-B2','Depleted',20.000,1),(21,'20','Row B1-B2','Depleted',20.000,1),(22,'21','Row B1-B2','Depleted',20.000,1),(23,'22','Row B1-B2','Depleted',20.000,1),(24,'23','Row B1-B2','Depleted',20.000,1),(25,'24','Row B1-B2','Depleted',20.000,1),(26,'25','Row B1-B2','Depleted',20.000,1),(27,'26','Row B1-B2','Depleted',20.000,1),(28,'27','Row B1-B2','Depleted',20.000,1),(29,'28','Row B1-B2','Depleted',20.000,1),(30,'29','Row A1-B1','Depleted',20.000,1),(31,'30','Row A1-B1','Depleted',20.000,1),(32,'31','Row A1-B1','Depleted',20.000,1),(33,'32','Row A1-B1','Depleted',20.000,1),(34,'33','Row A1-B1','Depleted',20.000,1),(35,'34','Row A1-B1','Depleted',20.000,1),(36,'35','Row A1-B1','Depleted',20.000,1),(37,'36','Row A1-B1','Depleted',20.000,1),(38,'37','Row A1-B1','Depleted',20.000,1),(39,'38','Row A1-B1','Depleted',20.000,1),(40,'39','Row A1-B1','Depleted',20.000,1),(41,'40','Row A1-B1','Depleted',20.000,1),(42,'41','Row A1-B1','Depleted',20.000,1),(43,'42','Row A1-B1','Depleted',20.000,1),(44,'43','Row A1-A2','Depleted',20.000,1),(45,'44','Row A1-A2','Depleted',20.000,1),(46,'45','Row A1-A2','Depleted',20.000,1),(47,'46','Row A1-A2','Depleted',20.000,1),(48,'47','Row A1-A2','Depleted',20.000,1),(49,'48','Row A1-A2','Depleted',20.000,1),(50,'49','Row A1-A2','Depleted',20.000,1),(51,'50','Row A1-A2','Depleted',20.000,1),(52,'51','Row A1-A2','Depleted',20.000,1),(53,'52','Row A1-A2','Depleted',20.000,1),(54,'53','Row A1-A2','Depleted',20.000,1),(55,'54','Row A1-A2','Depleted',20.000,1),(56,'55','Row A1-A2','Depleted',20.000,1),(57,'56','Row A1-A2','Depleted',20.000,1),(58,'57','1st elevation 10 m','Depleted',20.000,1),(59,'58','1st elevation 10 m','Depleted',20.000,1),(60,'59','1st elevation 10 m','Depleted',20.000,1),(61,'60','1st elevation 10 m','Depleted',20.000,1),(62,'61','1st elevation 10 m','Depleted',20.000,1),(63,'62','1st elevation 10 m','Depleted',20.000,1),(64,'63','1st elevation 10 m','Depleted',20.000,1),(65,'64','1st elevation 10 m','Depleted',20.000,1),(66,'65','1st elevation 10 m','Depleted',20.000,1),(67,'66','1st elevation 10 m','Depleted',20.000,1),(68,'67','1st elevation 10 m','Depleted',20.000,1),(69,'68','1st elevation 10 m','Depleted',20.000,1),(70,'69','2nd elevation 27 m','Depleted',20.000,1),(71,'70','2nd elevation 27 m','Depleted',20.000,1),(72,'71','2nd elevation 27 m','Depleted',20.000,1),(73,'72','2nd elevation 27 m','Depleted',20.000,1),(74,'73','2nd elevation 27 m','Depleted',20.000,1),(75,'74','2nd elevation 27 m','Depleted',20.000,1),(76,'75','2nd elevation 27 m','Depleted',20.000,1),(77,'76','2nd elevation 27 m','Depleted',20.000,1),(78,'77','2nd elevation 27 m','Depleted',20.000,1),(79,'78','2nd elevation 27 m','Depleted',20.000,1),(80,'79','2nd elevation 27 m','Depleted',20.000,1),(81,'80','2nd elevation 27 m','Depleted',20.000,1),(82,'81','2nd elevation 27 m','Depleted',20.000,1),(83,'82','2nd elevation 27 m','Depleted',20.000,1),(84,'83','2nd elevation 27 m','Depleted',20.000,1),(85,'84','2nd elevation 27 m','Depleted',20.000,1),(86,'85','2nd elevation 27 m','Depleted',20.000,1),(87,'86','3rd elevation 42 m','Depleted',20.000,1),(88,'87','3rd elevation 42 m','Depleted',20.000,1),(89,'88','3rd elevation 42 m','Depleted',20.000,1),(90,'89','3rd elevation 42 m','Depleted',20.000,1),(91,'90','3rd elevation 42 m','Depleted',20.000,1),(92,'91','3rd elevation 42 m','Depleted',20.000,1),(93,'92','3rd elevation 42 m','Depleted',20.000,1),(94,'93','3rd elevation 42 m','Depleted',20.000,1),(95,'94','3rd elevation 42 m','Depleted',20.000,1),(96,'95','3rd elevation 42 m','Depleted',20.000,1),(97,'96','3rd elevation 42 m','Depleted',20.000,1),(98,'97','3rd elevation 42 m','Depleted',20.000,1),(99,'98','3rd elevation 42 m','Depleted',20.000,1),(100,'99','3rd elevation 42 m','Depleted',20.000,1),(101,'100','3rd elevation 42 m','Depleted',20.000,1),(102,'101','3rd elevation 42 m','Depleted',20.000,1),(103,'102','3rd elevation 42 m','Depleted',20.000,1),(104,'103','4th elevation 55 m','Depleted',20.000,1),(105,'104','4th elevation 55 m','Depleted',20.000,1),(106,'105','4th elevation 55 m','Depleted',20.000,1),(107,'106','4th elevation 55 m','Depleted',20.000,1),(108,'107','4th elevation 55 m','Burried',0.000,1),(109,'108','4th elevation 55 m','Burried',0.000,1),(110,'109','4th elevation 55 m','Depleted',20.000,1),(111,'110','4th elevation 55 m','Depleted',20.000,1),(112,'111','4th elevation 55 m','Depleted',20.000,1),(113,'112','4th elevation 55 m','Depleted',20.000,1),(114,'113','4th elevation 55 m','Burried',0.000,1),(115,'114','4th elevation 55 m','Burried',0.000,1),(116,'115','4th elevation 55 m','Burried',0.000,1),(117,'116','4th elevation 55 m','Burried',0.000,1),(118,'117','4th elevation 55 m','Depleted',20.000,1),(119,'118','4th elevation 55 m','Depleted',20.000,1),(120,'119','4th elevation 55 m','Depleted',20.000,1),(121,'120','4th elevation 55 m','Depleted',20.000,1);
set identity_insert platform_inspectiondataanodesuveries off;


-- platform-inspectiondatascoursurveys
set identity_insert platform_inspectiondatascoursurveys on;

INSERT INTO platform_inspectiondatascoursurveys(ID,Leg,Depth,InspectionDataID) VALUES (1,'All',0.000,1);
set identity_insert platform_inspectiondatascoursurveys off;

--platform_inspectiondatas
update platform_inspectiondatas set inspectionlevel= 'MIGAS: Complete Inspection', inspectionyear=2019,isactive=1,platformid=1,
mechanicaldamage=NULL,floodedmembers=NULL,crack='No Crack found',numofmechanicaldamage= 0,numofcrack=0,numoffloodedmembers=10, inspectionremarks=NULL
where inspectiondataid=1 ;

-- platform_marinegrowthdatas 
set identity_insert platform_marinegrowthdatas on;
INSERT INTO platform_marinegrowthdatas(id,level,Elevation,Thickness,PlatformId) VALUES (1,'Level 1','EL (+) 7.8" to mudline',101.600,1);
set identity_insert platform_marinegrowthdatas off;

-- platform_corrosionallowancedatas
set identity_insert platform_corrosionallowancedatas on;
INSERT INTO platform_corrosionallowancedatas(id,Elevation,CorrosionAllowance,PlatformId) VALUES (4,'EL (+) 11"-6" to (-) 8-0"',0.5,1);
set identity_insert platform_corrosionallowancedatas off;

-- platform_seismicdatas
set identity_insert platform_seismicdatas on;
INSERT INTO platform_seismicdatas(id, Condition,PGA, PlatformId) VALUES (1,'Ductility Level Earthquake (2000 yrp)',0.250,1);
set identity_insert platform_seismicdatas off;

-- platform_pilecapacitydatas
set identity_insert platform_pilecapacitydatas on;
INSERT INTO platform_pilecapacitydatas(id, Description,Depth,UltimatePileCapacity,PlatformId) VALUES (1,'Pile penetration',276,2710.3,1);
set identity_insert platform_pilecapacitydatas off;

-- platform_pilecapacityanalysis
set identity_insert platform_pilecapacityanalyses on;
INSERT INTO platform_pilecapacityanalyses(id, leg, PilePenetration,DesignCapacity,TotalImposedLoad,PlatformId )
VALUES (1,'Leg A2',323.800,4746.400,1737.800,1),(2,'Leg A1',323.800,4746.400,1469.200,1),(3,'Leg B1',321.300,4712.500,1977.800,1),(4,'Leg B2',321.300,4712.500,2245.800,1);
set identity_insert platform_pilecapacityanalyses off;

-- platform_fatiquelifeanalysis
set identity_insert platform_fatiquelifeanalysis on;
INSERT INTO platform_fatiquelifeanalysis(id,platformid, JointID,Member,MemberType,Location,ActualYears,TargetYears ) 
VALUES (1,1,'JA02','-','-','Jacket leg',4879.000,80.000);
set identity_insert platform_fatiquelifeanalysis off;

select * from ME_Components