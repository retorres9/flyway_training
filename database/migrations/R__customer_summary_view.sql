CREATE OR REPLACE VIEW public.vw_customer_summary AS
SELECT
    id,
    first_name,
    last_name,
    CONCAT(first_name, ' ', last_name) AS full_name,
    email,
    phone_number,
    date_of_birth,
    address,
    created_at
FROM public.customers;
