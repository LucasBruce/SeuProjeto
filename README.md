As versões atuais do .NET, até o momento, não lidam bem com o versionamento
centralizado de bibliotecas. Basicamente, existem duas opções:

1. Suprimir os avisos manualmente adicionando esta configuração nos projetos
onde ocorrem os conflitos:

```xml
<PropertyGroup>
  <NoWarn>NU1604;NU1602</NoWarn>
</PropertyGroup>
```

2. Adicionar explicitamente as versões das bibliotecas diretamente
nos respectivos projetos onde são utilizadas, da forma tradicional.
Porém, nesse caso, não haverá um gerenciamento
centralizado de dependências.
