CREATE OR REPLACE FUNCTION public.fn_get_customer_full_name(
    p_customer_id INTEGER,
    p_uppercase BOOLEAN
)
RETURNS TEXT
LANGUAGE sql
STABLE
AS $$
    SELECT
        CASE
            WHEN p_uppercase THEN
                UPPER(CONCAT(first_name, ' ', last_name))
            ELSE
                CONCAT(first_name, ' ', last_name)
        END
    FROM public.customers
    WHERE id = p_customer_id;
$$;
