# 🅿️ Sistema de Estacionamento em C#

Projeto desenvolvido como desafio da **DIO** utilizando conceitos fundamentais de **C#**, **POO**, **manipulação de listas**, **interações via console** e **lógica de negócios**.

---

## 📌 Sobre o Projeto

O objetivo do sistema é simular o funcionamento básico de um estacionamento, permitindo:

* Cadastrar veículos
* Remover veículos
* Listar veículos estacionados

Durante a remoção, o sistema calcula o valor total a pagar com base em um valor inicial e um valor adicional por hora.

---

## 🛠️ Tecnologias Utilizadas

* **C#**
* ** .NET 7
* Programação Orientada a Objetos
* Manipulação de listas
* Interação por Console

---

## 📂 Estrutura do Projeto

```
Estacionamento-csharp/
│
├── Program.cs
├── Estacionamento.cs
├── Estacionamento-csharp.csproj
└── README.md
```

---

## 🚗 Funcionalidades

### ✔️ **Adicionar Veículo**

Solicita ao usuário a placa e armazena na lista interna.

### ✔️ **Remover Veículo**

* Solicita a placa
* Solicita o número de horas
* Calcula valor total com a fórmula:

  ```
  valor_total = valor_inicial + valor_por_hora * horas
  ```
* Exibe valor final e remove da lista

### ✔️ **Listar Veículos**

Exibe todas as placas cadastradas no estacionamento.

---

## ▶️ Como Executar o Projeto

1. Certifique-se de que você tem o **.NET SDK** instalado:

   ```
   dotnet --version
   ```

2. Clone o repositório:

   ```
   git clone git@github.com:pedroviana-UX/Estacionamento-csharp.git
   ```

3. Entre na pasta:

   ```
   cd Estacionamento-csharp
   ```

4. Execute o programa:

   ```
   dotnet run
   ```

---

## 📸 Exemplo de Execução

```
Digite a opção desejada:
1 - Adicionar veículo
2 - Remover veículo
3 - Listar veículos
0 - Encerrar
```

---

## 🧑‍💻 Autor

**Pedro Viana**
Desenvolvedor em formação, estudando C#, C++, Python, Git, .NET e desenvolvimento backend, buscando oportunidades de estágio em TI.

📎 GitHub: [https://github.com/pedroviana-UX](https://github.com/pedroviana-UX)
📎 LinkedIn: www.linkedin.com/in/pedro-viana-92b76223b

---

## ⭐ Considerações Finais

Este projeto foi construído com base no desafio da DIO, servindo como aprendizado prático em C#, lógica e organização de software.
Fique à vontade para contribuir, abrir issues ou sugerir melhorias!
Fique à vontade para entrar em contato comigo em caso de dúvidas.
