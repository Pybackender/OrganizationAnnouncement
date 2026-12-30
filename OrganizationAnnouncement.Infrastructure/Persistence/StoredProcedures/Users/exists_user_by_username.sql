CREATE OR REPLACE FUNCTION exists_user_by_username(p_username TEXT)
RETURNS BOOLEAN
LANGUAGE sql
AS $$
    SELECT EXISTS (
        SELECT 1
        FROM "Users"
        WHERE "Username" = p_username
    );
$$;
