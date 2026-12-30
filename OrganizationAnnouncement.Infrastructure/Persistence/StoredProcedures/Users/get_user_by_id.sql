CREATE OR REPLACE FUNCTION get_user_by_id(p_id INTEGER)
RETURNS SETOF "Users"
LANGUAGE sql
AS $$
    SELECT *
    FROM "Users"
    WHERE "Id" = p_id;
$$;
