# TASSARUF AI Assistant

**A locally hosted AI assistant integrating Large Language Models (LLMs), semantic search, and Retrieval-Augmented Generation (RAG) into a business management environment.**

> **Project status:** Beta  
> **Technology:** VB.NET · Ollama · SQL Server · RAG

![TASSARUF AI assistant](docs/images/assistant-screenshot.png)

## Overview

TASSARUF AI is an AI-powered assistant designed to help users interact with business-related information through natural-language queries.

The application combines locally hosted language models with a dedicated knowledge base and semantic retrieval to generate contextually relevant responses.

The system was designed for a local network environment, allowing multiple client computers to access AI capabilities through a centralized server.

## Key Features

- **Local LLM inference:** Uses Ollama to run language models locally.
- **Retrieval-Augmented Generation (RAG):** Retrieves relevant information from a dedicated knowledge base before generating responses.
- **Semantic search:** Uses vector embeddings to identify information relevant to user queries.
- **Business knowledge integration:** Connects the assistant to structured business information.
- **Centralized deployment:** Designed to support multiple client computers connected to a central server.
- **Configuration utility:** Includes a dedicated tool for configuring and testing application connectivity.
- **Logging:** Maintains application interaction logs for troubleshooting and monitoring.

## Architecture

The system is organized around three main components:

### 1. AI Assistant

The client-side application responsible for user interaction, query processing, retrieval, and response generation.

### 2. Configuration Tool

A separate utility used to configure the application and validate connections to the required services.

### 3. Centralized AI Infrastructure

The server-side environment provides:
- Local LLM inference through Ollama.
- SQL Server database connectivity.
- The knowledge base used by the retrieval system.

## Technology Stack

| Component | Technology |
|---|---|
| Application development | VB.NET |
| Language model runtime | Ollama |
| Embeddings | BGE-M3 |
| Database | Microsoft SQL Server |
| AI architecture | Retrieval-Augmented Generation |
| Deployment | Windows / Local Area Network |

## Development

The project went through two main implementation stages:

- **Prototype:** Initial AI integration developed and tested within a simplified business application environment.
- **Production:** Adaptation of the application for deployment in the full business environment, including a dedicated configuration utility and centralized infrastructure.

The two implementations share the same core AI functionality, with differences primarily in application integration and configuration management.

## Project Status

The application reached a beta deployment stage.

The project demonstrates the integration of local language models, semantic retrieval, database connectivity, and desktop application development into a practical business-oriented AI system.

## Documentation

- **[ARCHITECTURE.md](ARCHITECTURE.md)**: solution layout, runtime flows, the RAG pipeline step by step, and known limitations.
- **Knowledge-base schema** (SQL Server):

![Knowledge base schema](docs/images/knowledge-base-schema.jpg)
