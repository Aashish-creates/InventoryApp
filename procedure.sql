CREATE PROCEDURE sp_saveCustomerDetails 
    @customerid INT,
    @firstname VARCHAR(50),
    @lastname VARCHAR(50),
    @email VARCHAR(100),
    @phone BIGINT,
    @registrationdate DATE
AS
BEGIN
    INSERT INTO CustomerDetails
    (
        customerId,
        firstName,
        lastName,
        email,
        phone,
        registrationDate
    )
    VALUES
    (
        @customerid,
        @firstname,
        @lastname,
        @email,
        @phone,
        @registrationdate
    );
END;
GO
