# PDF Tools Console (C# .NET 8)

Um utilitário de linha de comando para manipulação de arquivos **PDF** usando **PdfSharpCore** (MIT).

## ✨ Funcionalidades

- **Mapear formulários (AcroForm)**  
  Lista os campos de formulário existentes em um PDF e gera um arquivo **JSON template** com os nomes para preenchimento posterior.

- **Preencher formulários**  
  Lê um JSON preenchido e gera um novo PDF com os valores nos campos.

- **Adicionar carimbos**  
  Insere **texto** ou **imagem** em posições específicas dentro de uma página do PDF.

## 🛠️ Tecnologias

- [.NET 8](https://dotnet.microsoft.com/)
- [PdfSharpCore](https://github.com/ststeiger/PdfSharpCore) (MIT)
- [SixLabors.ImageSharp](https://github.com/SixLabors/ImageSharp) (MIT)

## 📦 Instalação

Clone o repositório e restaure os pacotes:

```bash
git clone https://github.com/sua-org/sua-repo.git
cd sua-repo
dotnet restore
```

## 🚀 Uso

Rode o console:

```bash
dotnet run
```

Você verá o menu interativo:

```
=== PDF Tools (PdfSharpCore) ===
1) Carimbar (texto/imagem)
2) Listar campos (gera JSON template)
3) Preencher formulário via JSON
Escolha (1/2/3):
```

### 🔹 Carimbar PDF
Permite adicionar um texto ou uma imagem (por exemplo, uma assinatura escaneada) em coordenadas X/Y da página.

### 🔹 Listar campos
Gera um **JSON template** com todos os campos de formulário encontrados no PDF.

### 🔹 Preencher formulário via JSON
Usa um arquivo JSON com valores para preencher automaticamente os campos do formulário no PDF e salvar como um novo arquivo.

## ⚠️ Observações

- As coordenadas usam **pontos (pt)**.  
  - 1 mm ≈ 2.83465 pt  
  - Origem (0,0) = canto **inferior esquerdo** da página.  
- `NeedAppearances = true` é configurado para garantir que os valores apareçam corretamente em leitores de PDF.  
- Este utilitário não cria **assinatura digital criptográfica**, apenas carimbos visuais e preenchimento de formulários.

## 📜 Licença

Este projeto está licenciado sob a [MIT License](LICENSE).
