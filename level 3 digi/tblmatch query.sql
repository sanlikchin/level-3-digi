CREATE TABLE tblMatch (
    MatchId INT PRIMARY KEY IDENTITY(1,1),
    MatchDate DATETIME,
    HomeTeam INT,
    AwayTeam INT,
    HomeScore INT,
    AwayScore INT,

    CONSTRAINT fk_HomeTeam
        FOREIGN KEY (HomeTeam)
        REFERENCES tblTeam(TeamId),

    CONSTRAINT fk_AwayTeam
        FOREIGN KEY (AwayTeam)
        REFERENCES tblTeam(TeamId)
);
