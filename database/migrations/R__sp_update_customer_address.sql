CREATE OR REPLACE PROCEDURE public.sp_update_customer_address(
    p_customer_id INTEGER,
    p_address VARCHAR(255)
)
LANGUAGE plpgsql
AS $$
BEGIN
    UPDATE public.customers
    SET address = p_address
    WHERE id = p_customer_id;
END;
$$;
