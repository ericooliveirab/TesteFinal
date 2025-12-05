CREATE TABLE "cadastros" (
    id INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    texto VARCHAR(1500) NOT NULL,
    numero INTEGER NOT NULL
);

CREATE TABLE cadastro_logs (
    id INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    id_cadastro INT NOT NULL,
    texto VARCHAR(1500) NOT NULL,
    operacao VARCHAR(10) NOT NULL,
    datahora TIMESTAMP NOT NULL DEFAULT NOW()
);

CREATE OR REPLACE FUNCTION log_cadastro_operacoes()
RETURNS TRIGGER AS $$
BEGIN
    IF (TG_OP = 'INSERT') THEN
        INSERT INTO cadastro_log (id_cadastro, texto, operacao)
        VALUES (NEW.id, NEW.texto, 'INSERT');
        RETURN NEW;
    ELSIF (TG_OP = 'UPDATE') THEN
        INSERT INTO cadastro_log (id_cadastro, texto, operacao)
        VALUES (NEW.id, NEW.texto, 'UPDATE');
        RETURN NEW;
    ELSIF (TG_OP = 'DELETE') THEN
        INSERT INTO cadastro_log (id_cadastro, texto, operacao)
        VALUES (OLD.id, OLD.texto, 'DELETE');
        RETURN OLD;
    END IF;
    
    RETURN NULL;
END;
$$ LANGUAGE plpgsql;

CREATE TRIGGER cadastro_insert_trigger
AFTER INSERT ON cadastro
FOR EACH ROW
EXECUTE FUNCTION log_cadastro_operacoes();

CREATE TRIGGER cadastro_update_trigger
AFTER UPDATE ON cadastro
FOR EACH ROW
EXECUTE FUNCTION log_cadastro_operacoes();

CREATE TRIGGER cadastro_delete_trigger
AFTER DELETE ON cadastro
FOR EACH ROW
EXECUTE FUNCTION log_cadastro_operacoes();