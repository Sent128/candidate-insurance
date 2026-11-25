### Local Development

```
cd back-end
dotnet restore
dotnet ef database update --project . --startup-project .
dotnet run
```

### Test Development

```
cd back-end
dotnet test tests/PolicyHub.UnitTests \
  /p:CollectCoverage=true \
  /p:CoverletOutputFormat=cobertura \
  /p:Threshold=70 /p:ThresholdType=line \
  /p:Include="[back-end]*PolicyHub.Domain*,[back-end]*PolicyHub.Application*"
```
