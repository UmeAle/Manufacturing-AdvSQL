USE [AssemblyFactoryDatabase];
GO

BEGIN TRY
    BEGIN TRANSACTION;

    -- 1. Clear transactional data first
    DELETE FROM RestockRequest;
    DELETE FROM LampAssembly;

    -- 2. Reset all bins back to their original starting capacities
    UPDATE b
    SET 
        b.CurrentCount = p.StartingBinCapacity,
        b.MaxCapacity = p.StartingBinCapacity,
        b.LowThreshold = 5,
        b.LastRestock = NULL
    FROM Bin b
    INNER JOIN Part p ON b.PartID = p.PartID;

    -- 3. Reset workstation assignments to original employees
    UPDATE Workstation
    SET AssignedEmployeeID =
        CASE StationCode
            WHEN 'WS1' THEN 1
            WHEN 'WS2' THEN 2
            WHEN 'WS3' THEN 3
            ELSE AssignedEmployeeID
        END;

    -- 4. Reset configuration values to original defaults
    UPDATE Configuration
    SET ConfigurationValue =
        CASE ConfigurationKey
            WHEN 'TimeScale' THEN '1'
            WHEN 'OrderQuantity' THEN '100'
            WHEN 'LowBinThreshold' THEN '5'
            WHEN 'RunnerRefillIntervalMinutes' THEN '5'
            WHEN 'ExperiencedAssemblySeconds' THEN '60'
            WHEN 'NewWorkerTimeMultiplier' THEN '1.5'
            WHEN 'AssemblyVariancePercent' THEN '10'
            WHEN 'SuperWorkerTimeMultiplier' THEN '0.85'
            WHEN 'NewDefectRate' THEN '0.0085'
            WHEN 'ExperiencedDefectRate' THEN '0.005'
            WHEN 'SuperDefectRate' THEN '0.0015'
            ELSE ConfigurationValue
        END;

    -- 5. Reseed identity columns so IDs start over cleanly
    DBCC CHECKIDENT ('RestockRequest', RESEED, 0);
    DBCC CHECKIDENT ('LampAssembly', RESEED, 0);

    COMMIT TRANSACTION;
    PRINT 'Database reset completed successfully.';
END TRY
BEGIN CATCH
    ROLLBACK TRANSACTION;
    PRINT 'Database reset failed.';
    THROW;
END CATCH;
GO