-- Crea/actualiza el SP
CREATE OR REPLACE PROCEDURE sp_create_user(
    IN  p_full_name TEXT,
    IN  p_phone TEXT,
    IN  p_address TEXT,
    IN  p_country_id INT,
    IN  p_department_id INT,
    IN  p_municipality_id INT,
    OUT p_user_id INT
)
LANGUAGE plpgsql
AS $$
BEGIN
    -- Validaciones básicas
    IF p_full_name IS NULL OR length(trim(p_full_name)) < 3 THEN
        RAISE EXCEPTION 'FullName inválido';
END IF;

    IF p_phone IS NULL OR length(trim(p_phone)) < 7 THEN
        RAISE EXCEPTION 'Phone inválido';
END IF;

    IF p_address IS NULL OR length(trim(p_address)) < 5 THEN
        RAISE EXCEPTION 'Address inválido';
END IF;

    -- Existencias
    IF NOT EXISTS (SELECT 1 FROM countries c WHERE c."Id" = p_country_id) THEN
        RAISE EXCEPTION 'CountryId no existe';
END IF;

    IF NOT EXISTS (SELECT 1 FROM departments d WHERE d."Id" = p_department_id AND d."CountryId" = p_country_id) THEN
        RAISE EXCEPTION 'DepartmentId no existe o no pertenece al país';
END IF;

    IF NOT EXISTS (SELECT 1 FROM municipalities m WHERE m."Id" = p_municipality_id AND m."DepartmentId" = p_department_id) THEN
        RAISE EXCEPTION 'MunicipalityId no existe o no pertenece al departamento';
END IF;

INSERT INTO users("FullName", "Phone", "Address", "CountryId", "DepartmentId", "MunicipalityId", "CreatedAt")
VALUES (p_full_name, p_phone, p_address, p_country_id, p_department_id, p_municipality_id, now())
    RETURNING "Id" INTO p_user_id;
END;
$$;
