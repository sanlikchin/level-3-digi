CREATE TABLE tblTeam (
    TeamId INT PRIMARY KEY IDENTITY(1,1),
    Team VARCHAR(100),
    HouseId INT,
    CONSTRAINT fk_House
    FOREIGN KEY (HouseId)
    REFERENCES tblHouse(house_id)
);
