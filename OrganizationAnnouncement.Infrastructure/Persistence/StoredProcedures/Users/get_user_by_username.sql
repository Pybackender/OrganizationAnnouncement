CREATE OR REPLACE FUNCTION get_user_by_username(p_username TEXT)
RETURNS SETOF "Users"
LANGUAGE sql
AS $$
    SELECT *
    FROM "Users"
    WHERE "Username" = p_username;
$$;
