ALTER TABLE public.customers
ADD COLUMN status VARCHAR(20)
NOT NULL DEFAULT 'active';

ALTER TABLE public.customers
ADD CONSTRAINT chk_customers_status
CHECK (status IN ('active', 'inactive', 'suspended'));
