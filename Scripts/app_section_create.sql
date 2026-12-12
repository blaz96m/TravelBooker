CREATE TABLE lookup.app_section (
	id int8 GENERATED ALWAYS AS IDENTITY( INCREMENT BY 1 MINVALUE 1 MAXVALUE 9223372036854775807 START 1 CACHE 1 NO CYCLE) NOT NULL,
	"name" varchar(300) NOT NULL,
	date_created timestamptz DEFAULT now() NOT NULL,
	date_updated timestamptz DEFAULT now() NOT NULL,
	abrv text NOT NULL,
	CONSTRAINT app_section_pkey PRIMARY KEY (id),
	CONSTRAINT uq_abrv UNIQUE (abrv)
);