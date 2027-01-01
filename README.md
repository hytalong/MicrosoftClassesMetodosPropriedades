# Microsoft Applied Skills: Introdução a Classes, Propriedades e Métodos em C#

Este projeto é um estudo prático baseado no curso da Microsoft **"Get started with classes, properties, and methods in C#"** da formação **Microsoft Applied Skills**.

## 📚 Sobre o Projeto

Este repositório contém exemplos práticos e organizados sobre os fundamentos de Programação Orientada a Objetos (POO) em C#, com foco em:
- **Classes e Objetos**: Estrutura, instanciação e inicialização
- **Propriedades**: Getters, setters, init accessors e propriedades automáticas
- **Métodos**: Assinaturas, parâmetros opcionais, value/reference types
- **Inicializadores**: Object initializers, index initializers, copy constructors

## 🎯 Objetivo

Aprender e praticar os conceitos fundamentais de C# através de exemplos claros, comentados em português e organizados por tópico, permitindo testar cada conceito de forma interativa.

## 📁 Estrutura do Projeto

```
ClassesPropertiesAndMethods/
├── Program.cs                                    # Menu interativo principal
├── OptionalNamespace.cs                         # Exemplo: Parâmetros opcionais
│
├── ImplementacaoMetodosExtensao/                # Métodos de Extensão
│   ├── PersonNamespace.cs
│   ├── PersonExtensionsNamespace.cs
│   └── ExtensionMethodDemo.cs
│
├── AssinaturasDeMetodo/                         # Assinaturas de Método
│   ├── ImplementeOsMetodosEParametrosDaClasse/
│   ├── InvocacaoDeMetodo/
│   ├── ParametrosDeTipoValor/
│   ├── ParametrosDeTipoReferencia/
│   ├── ColecoeDeParametros/
│   ├── ValoresDeRetornoDosMetodos/
│   └── MembrosComCorpoExpressivo/
│
├── RestringirOAcessoAsPropriedades/             # Acesso a Propriedades
│   ├── ModificadoresDeAcessoEmPropriedadesEAcessadores/
│   ├── RestringirAAcessibilidadeDoAcessador/
│   ├── PropriedadesEstaticasSomenteLeitura/
│   └── AcessadoresPrivados/
│
├── ExamineAsPropriedadesImplementadasAutomaticamente/ # Auto-Properties
│   ├── PropriedadesImplementadasAutomaticamente/
│   ├── PropriedadesComCamposDeSuporte/
│   └── ImplementeUmaClasseLeve/
│
├── ComeceAUsarPropriedadesEAcessadoresDeClasse/ # Propriedades e Acessadores
│   ├── UsandoPropriedades/
│   ├── MembrosComCorpoExpressivo/
│   ├── PropriedadesDeSuportoDeCampo/
│   └── PropriedadesObrigatorias/
│
└── InstanciarObjetosUsandoInicializadoresEConstrutoresDeCopia/
	├── InicializadoresDeObjetos/
	├── InicializadoresComModificadorRequerido/
	├── InicializadoresComAcessadorInit/
	├── InicializadoresComPropriedadesTipoClasse/
	├── OrdemDeExecucaoInicializadores/
	└── ConstrutoresDeCopia/
```

## 🚀 Como Executar

### Pré-requisitos
- .NET 10 ou superior
- Visual Studio 2026 (Community Edition ou superior)
- PowerShell (opcional, para linha de comando)

### Via Visual Studio

1. Abra o arquivo `ClassesPropertiesAndMethods.slnx` no Visual Studio
2. Pressione **Ctrl+F5** para executar sem debug
3. Navegue pelo menu interativo para testar os exemplos

### Via PowerShell

```powershell
cd C:\MeusProjetos\EstudoClassesPropertiesAndMethods\ClassesPropertiesAndMethods
dotnet run
```

## 📖 Tópicos Cobertos

### 1. **Parâmetros Opcionais** (`OptionalNamespace.cs`)
- Definição de parâmetros com valores padrão
- Chamada de métodos com argumentos omitidos
- Uso de parâmetros nomeados

**Conceitos-chave:**
```csharp
public void Method(int required, string optional = "default", int num = 10)
```

### 2. **Métodos de Extensão** (`ImplementacaoMetodosExtensao/`)
- Adicionar métodos a classes existentes sem herança
- Usar a palavra-chave `this` em parâmetros estáticos
- Expandir funcionalidade de tipos pré-definidos

**Exemplo:**
```csharp
public static void DisplayFullName(this Person person)
{
	Console.WriteLine($"Full Name: {person.FirstName} {person.LastName}");
}
```

### 3. **Assinaturas de Método** (`AssinaturasDeMetodo/`)

#### 3.1 Invocação de Método
- Passar argumentos de diferentes formas
- Usar literais e expressões

#### 3.2 Parâmetros por Valor (Value Types)
- Tipos primitivos (int, double, bool, etc.)
- Mudanças aos parâmetros não afetam o original

#### 3.3 Parâmetros por Valor (Reference Types)
- Classes e objetos
- Alteração de membros do objeto afeta o original

#### 3.4 Parâmetros por Referência (ref)
- Passar por referência com `ref`
- Reatribuição do parâmetro afeta a variável original

#### 3.5 Coleções de Parâmetros (params)
- Usar `params` para número variável de argumentos
- Trabalhar com IEnumerable

#### 3.6 Valores de Retorno
- Retornar valores únicos e tuplas
- Usar tuplas nomeadas para melhor legibilidade

#### 3.7 Membros com Corpo Expressivo
- Propriedades e métodos com `=>`
- Código mais conciso e legível

### 4. **Restringir Acesso às Propriedades** (`RestringirOAcessoAsPropriedades/`)

#### 4.1 Modificadores de Acesso
- `public`, `private`, `protected`, `internal`
- Combinações de acessibilidade em getter/setter

#### 4.2 Propriedade Somente Leitura
- Apenas getter, sem setter
- Valores definidos apenas no construtor

#### 4.3 Init Keyword
- Propriedades podem ser definidas apenas na inicialização
- Após criação, a propriedade é imutável

#### 4.4 Acessador Protegido
- Setter protegido: acessível apenas em classes derivadas
- Getter público: acessível de qualquer lugar

#### 4.5 Propriedades Estáticas Somente Leitura
- Compartilhadas por todas as instâncias
- Contadores, constantes, etc.

#### 4.6 Acessadores Privados
- Getter público, setter privado
- Controle fino sobre mutabilidade

### 5. **Propriedades Implementadas Automaticamente** (`ExamineAsPropriedadesImplementadasAutomaticamente/`)

#### 5.1 Auto-Properties
- Redução de boilerplate com `{ get; set; }`
- Backing fields gerados automaticamente

#### 5.2 Auto-Properties com Inicializador
- Valores padrão inline
- Validação no setter

#### 5.3 Propriedades com Campo de Suporte (field-scoped properties)
- Usar `field` para acessar o backing field (C# 13+)
- Validação e transformação de dados

#### 5.4 Propriedade Required
- Garantir que propriedades sejam inicializadas
- SetsRequiredMembers em construtores

#### 5.5 Classes Leves (Lightweight)
- Object initializers para instanciação
- Factory methods para criação customizada

### 6. **Usando Propriedades e Acessadores** (`ComeceAUsarPropriedadesEAcessadoresDeClasse/`)

#### 6.1 Get Accessor
- Recuperar valores de propriedades
- Computar valores sob demanda

#### 6.2 Set Accessor
- Atribuir valores a propriedades
- Executar lógica de validação

#### 6.3 Init Accessor
- Combinação de set e init
- Propriedade atribuível após inicialização

#### 6.4 Membros com Corpo Expressivo
- Propriedades e métodos com expressão lambda
- Sintaxe limpa e funcional

#### 6.5 Propriedades de Suporte de Campo
- Usar backing field com `field` keyword
- Transformar valores automaticamente

#### 6.6 Propriedades Obrigatórias
- Garantir preenchimento de dados críticos
- Compilador enforça inicialização

### 7. **Inicializadores de Objetos** (`InstanciarObjetosUsandoInicializadoresEConstrutoresDeCopia/`)

#### 7.1 Inicializadores de Objetos Básicos
- Sintaxe `new Class { Prop1 = value1, Prop2 = value2 }`
- Combinação com construtores

#### 7.2 Inicializadores de Índice
- Usar indexadores na inicialização
- Trabalhar com matrizes e coleções

#### 7.3 Inicializadores com Modificador Required
- Obrigar inicialização de propriedades críticas
- Validação em tempo de compilação

#### 7.4 Inicializadores com Acessador Init
- Propriedades imutáveis após inicialização
- Proteger dados críticos

#### 7.5 Inicializadores com Propriedades de Tipo Classe
- P ropriedades que são objetos complexos
- Inicializar objetos aninhados

#### 7.6 Ordem de Execução
- Construtor → Propriedades → Validações
- Entender o fluxo de inicialização

#### 7.7 Construtores de Cópia
- Criar nova instância copiando outra
- `public Person(Person other) { ... }`
- Útil para clonar objetos

## 💡 Conceitos Importantes

### Tipos por Valor vs Tipos por Referência

| Aspecto | Por Valor | Por Referência |
|---------|-----------|----------------|
| Tipos | int, double, bool, struct | class, string, array |
| Armazenamento | Stack | Heap |
| Cópia | Cria nova instância | Cria nova referência |
| Igualdade | Valor da variável | Referência do objeto |

### Modificadores de Acesso

| Modificador | Classe | Mesmo Assembly | Herança | Externo |
|-------------|--------|-----------------|---------|---------|
| `public` | ✅ | ✅ | ✅ | ✅ |
| `protected` | ✅ | ✅ | ✅ | ❌ |
| `internal` | ✅ | ✅ | ❌ | ❌ |
| `private` | ✅ | ❌ | ❌ | ❌ |

## 🔍 Exemplos de Uso

### Propriedade com Get/Set
```csharp
public class Person
{
	private string _name;

	public string Name
	{
		get { return _name; }
		set { _name = value; }
	}
}
```

### Auto-Property com Inicializador
```csharp
public class Person
{
	public string Name { get; set; } = "Unknown";
	public int Age { get; set; }
}
```

### Propriedade com Init
```csharp
public class Person
{
	public string Name { get; init; }
	public int Age { get; set; }
}

var p = new Person { Name = "John", Age = 30 };
p.Name = "Jane"; // ❌ Erro: init-only property
p.Age = 31;      // ✅ OK
```

### Método com Params
```csharp
public static int Sum(params int[] numbers)
{
	return numbers.Sum();
}

int result = Sum(1, 2, 3, 4, 5); // resultado: 15
```

### Método de Extensão
```csharp
public static class StringExtensions
{
	public static int CountVowels(this string text)
	{
		return text.Count(c => "aeiouAEIOU".Contains(c));
	}
}

string s = "Hello World";
int vowels = s.CountVowels(); // resultado: 3
```

## 📚 Referências

- [Microsoft Learn - Introdução a Classes em C#](https://learn.microsoft.com/pt-br/training/modules/get-started-with-c-sharp-part-6/)
- [Microsoft Applied Skills - Get started with classes, properties, and methods in C#](https://learn.microsoft.com/en-us/credentials/certifications/skills-endorsements/)
- [Documentação oficial do C#](https://learn.microsoft.com/pt-br/dotnet/csharp/)
- [C# specification](https://github.com/dotnet/csharplang/tree/main/spec)

## 🎓 Conceitos de Aprendizado

### Quando usar cada tipo de propriedade:

1. **Auto-property simples**: Quando não há lógica especial
   ```csharp
   public string Name { get; set; }
   ```

2. **Property com lógica**: Quando precisa validar ou transformar
   ```csharp
   private string _name;
   public string Name 
   { 
	   get => _name;
	   set => _name = value?.Trim();
   }
   ```

3. **Read-only property**: Para valores imutáveis
   ```csharp
   public string Id { get; }
   ```

4. **Init-only property**: Para imutabilidade após inicialização
   ```csharp
   public string Id { get; init; }
   ```

5. **Required property**: Para dados obrigatórios
   ```csharp
   public required string Name { get; set; }
   ```

## 🛠️ Dicas Práticas

✅ **DO**:
- Use auto-properties quando não houver lógica especial
- Use properties com init para evitar alterações acidentais
- Use required para garantir dados críticos
- Use extension methods para estender funcionalidade
- Use object initializers para código mais legível

❌ **DON'T**:
- Não use public fields (use properties em vez disso)
- Não misture lógica complexa em getters/setters
- Não crie parâmetros opcionais demais (máximo 3-4)
- Não exponha detalhes de implementação interna

## 📝 Notas Importantes

- Todos os exemplos compilam e executam com sucesso no .NET 10
- Comentários estão em português para melhor compreensão
- Cada exemplo é independente e pode ser testado isoladamente
- O menu interativo permite visualizar a saída de cada conceito
- Use `Ctrl+Shift+B` para compilar o projeto inteiro

## 🤝 Contribuições

Este é um projeto de estudo. Sinta-se livre para:
- Adicionar mais exemplos
- Melhorar explicações
- Corrigir erros
- Expandir com mais tópicos

## 📄 Licença

Este projeto segue a licença MIT. Veja LICENSE para detalhes.

## 🙏 Agradecimentos

Agradecimentos à Microsoft por fornecer o curso e os recursos educacionais de alta qualidade através do programa Microsoft Applied Skills.

---

**Última atualização**: Dezembro de 2024  
**Versão .NET**: 10.0  
**Visual Studio**: 2026 Community Edition
