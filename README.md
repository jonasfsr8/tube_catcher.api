# 🎥 Video Download API

API desenvolvida em ASP.NET Core Web API responsável por:

- Cadastro e autenticação de usuários
- Controle de acesso à plataforma
- Recebimento das solicitações de download
- Publicação de mensagens para processamento assíncrono
- Gerenciamento dos formatos disponíveis para download

## 🚀 Tecnologias

- ASP.NET Core Web API
- JWT Authentication
- RabbitMQ
- Entity Framework Core
- SQL Server
- Docker
- CQRS

## 📌 Funcionalidades

- Cadastro de usuários
- Login com autenticação JWT
- Solicitação de download de vídeos do YouTube
- Escolha de formatos de vídeo
- Publicação das requisições para processamento em background

## 🏗️ Arquitetura

```text
Frontend -> API -> RabbitMQ -> Consumer -> Download Service
```

---

## 👨‍💻 Author

Project created only for learning purposes.