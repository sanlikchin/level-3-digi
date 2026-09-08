CREATE TABLE tblPlayer (
    PlayerId INT PRIMARY KEY IDENTITY(1,1),
    FirstName VARCHAR(100),
    LastName VARCHAR(100),
    Positions VARCHAR(100),
    YearGroup INT,
    HouseId INT,
    TeamId INT,

    CONSTRAINT fk_House
        FOREIGN KEY (HouseId)
        REFERENCES tblHouse(HouseId),

    CONSTRAINT fk_Team
        FOREIGN KEY (TeamId)
        REFERENCES tblTeam(TeamId)
);


