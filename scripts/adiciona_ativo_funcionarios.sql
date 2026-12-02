-- ============================================================================
-- Coluna ativo em funcionarios — Sistema de Cadastro (MySQL)
--
-- POR QUE:
--   Funcionario que sai da instituicao nao pode ser apagado quando ja tem
--   historico (vinculos com acolhidos, medicamentos programados, administracoes):
--   as chaves estrangeiras sao RESTRICT para manter a rastreabilidade. Em vez de
--   apagar, o administrador inativa o funcionario: ele continua nos historicos e
--   relatorios, mas nao pode ser usado em novas administracoes de medicamento.
--   Segue o mesmo padrao do campo ativo de contas_login.
--
-- O QUE FAZ:
--   Deixa a coluna ativo como TINYINT(1) NOT NULL DEFAULT 1. Funcionarios que
--   ja existiam (ou ficaram com NULL) passam a ser ativos. O back-end le o campo
--   como bool: um NULL na tabela quebra a listagem de funcionarios.
--
-- ANTES DE RODAR:
--   * FACA BACKUP do banco (ex.: mysqldump).
--   * O banco deste projeto e gerido por SQL manual (NAO rodar dotnet ef database
--     update). Rode ANTES de publicar o back-end novo.
--   * Se a coluna ainda NAO existir, rode antes:
--       ALTER TABLE funcionarios ADD COLUMN ativo TINYINT(1) NULL AFTER id_instituicao;
-- ============================================================================

UPDATE funcionarios SET ativo = 1 WHERE ativo IS NULL;

ALTER TABLE funcionarios
    MODIFY COLUMN ativo TINYINT(1) NOT NULL DEFAULT 1;

-- Conferencia (opcional): deve mostrar NO em Null e 1 em Default.
-- SHOW COLUMNS FROM funcionarios LIKE 'ativo';
