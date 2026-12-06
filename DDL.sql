CREATE DATABASE MediaProduction;
GO

USE MediaProduction;

-- PROJECT
CREATE TABLE PROJECT (
    Proj_ID INT NOT NULL,
    Title VARCHAR(255) NOT NULL,
    Budget DECIMAL(10,2) NOT NULL,
    Deadline DATE NOT NULL,

    PRIMARY KEY (Proj_ID)
);

-- STUDIO
CREATE TABLE STUDIO (
    Studio_ID INT NOT NULL,
    Type VARCHAR(100) NOT NULL,
    Wing VARCHAR(100) NOT NULL,

    PRIMARY KEY (Studio_ID)
);

-- SESSION (Weak Entity)
CREATE TABLE SESSION (
    Session_No INT NOT NULL,
    Proj_ID INT NOT NULL,
    Studio_ID INT NOT NULL,
    Date DATE NOT NULL,

    PRIMARY KEY (Session_No, Proj_ID),

    FOREIGN KEY (Proj_ID)
        REFERENCES PROJECT(Proj_ID),

    FOREIGN KEY (Studio_ID)
        REFERENCES STUDIO(Studio_ID)
);

-- PROFESSIONAL
CREATE TABLE PROFESSIONAL (
    Professional_ID INT NOT NULL,
    Name VARCHAR(255) NOT NULL,
    Total_Projects INT,

    PRIMARY KEY (Professional_ID)
);

-- EQUIPMENT

CREATE TABLE EQUIPMENT (
    Serial_Number INT NOT NULL,
    Type VARCHAR(100) NOT NULL,

    PRIMARY KEY (Serial_Number)
);

-- STAFFED_BY RELATIONSHIP
CREATE TABLE STAFFED_BY (
    Professional_ID INT NOT NULL,
    Session_No INT NOT NULL,
    Proj_ID INT NOT NULL,

    PRIMARY KEY (
        Professional_ID,
        Session_No,
        Proj_ID
    ),

    FOREIGN KEY (Professional_ID)
        REFERENCES PROFESSIONAL(Professional_ID),

    FOREIGN KEY (Session_No, Proj_ID)
        REFERENCES SESSION(Session_No, Proj_ID)
);

-- MULTIVALUED ATTRIBUTE: SKILLS
CREATE TABLE PROFESSIONAL_SKILLS (
    Professional_ID INT NOT NULL,
    Skills VARCHAR(100) NOT NULL,

    PRIMARY KEY (Professional_ID, Skills),

    FOREIGN KEY (Professional_ID)
        REFERENCES PROFESSIONAL(Professional_ID)
);

-- ASSIGNMENT RELATIONSHIP
CREATE TABLE ASSIGNMENT (
    Professional_ID INT NOT NULL,
    Serial_Number INT NOT NULL,
    Session_No INT NOT NULL,
    Proj_ID INT NOT NULL,

    Condition VARCHAR(255) NOT NULL,

    Responsible_Professional_ID INT NOT NULL,

    PRIMARY KEY (
        Professional_ID,
        Serial_Number,
        Session_No,
        Proj_ID
    ),

    FOREIGN KEY (Professional_ID)
        REFERENCES PROFESSIONAL(Professional_ID),

    FOREIGN KEY (Serial_Number)
        REFERENCES EQUIPMENT(Serial_Number),

    FOREIGN KEY (Session_No, Proj_ID)
        REFERENCES SESSION(Session_No, Proj_ID),

    FOREIGN KEY (Responsible_Professional_ID)
        REFERENCES PROFESSIONAL(Professional_ID)
);