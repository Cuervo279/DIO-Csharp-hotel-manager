# 🏨 Desafio de Projeto - Sistema de Hospedagem em C#

Este desafio faz parte da **trilha .NET da DIO** no módulo *Explorando a linguagem C#*.  
O objetivo é aplicar os conhecimentos adquiridos para criar um **sistema de hospedagem** que gerencie hóspedes, suítes e reservas em um hotel.

---

## 📌 Contexto

Você foi contratado para desenvolver um sistema que permita realizar reservas em um hotel.  
Para isso, será necessário implementar as seguintes classes:

- **Pessoa** → Representa o hóspede.
- **Suíte** → Representa a acomodação disponível.
- **Reserva** → Responsável por relacionar os hóspedes e a suíte reservada.

O sistema deve calcular corretamente:
- A **quantidade de hóspedes** em uma reserva.
- O **valor total da diária**, aplicando um desconto de **10%** para reservas com duração **maior ou igual a 10 dias**.

---

## ✅ Regras e Validações

1. **Capacidade da Suíte**  
   - Não deve ser possível reservar uma suíte com capacidade menor do que a quantidade de hóspedes.  
   - Exemplo: Suíte com capacidade de 2 pessoas não pode receber 3 hóspedes → deve lançar uma **exception**.

2. **Método `ObterQuantidadeHospedes()`**  
   - Deve retornar a quantidade total de hóspedes cadastrados na reserva.

3. **Método `CalcularValorDiaria()`**  
   - Deve calcular corretamente o valor da diária:  
     ```
     valorTotal = diasReservados * valorDiaria
     ```
   - Caso a reserva seja **igual ou maior que 10 dias**, aplicar **10% de desconto**:
     ```
     valorTotalComDesconto = valorTotal * 0.9
     ```

---

## 📂 Estrutura esperada das classes

```mermaid
classDiagram
    class Pessoa {
        +string Nome
        +string Sobrenome
    }

    class Suite {
        +string TipoSuite
        +int Capacidade
        +decimal ValorDiaria
    }

    class Reserva {
        -List<Pessoa> Hospedes
        -Suite Suite
        -int DiasReservados
        +CadastrarHospedes(List<Pessoa>)
        +CadastrarSuite(Suite)
        +int ObterQuantidadeHospedes()
        +decimal CalcularValorDiaria()
    }
