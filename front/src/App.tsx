import { zodResolver } from "@hookform/resolvers/zod";
import {
  Alert,
  Box,
  Button,
  Container,
  FormControl,
  FormControlLabel,
  FormHelperText,
  FormLabel,
  MenuItem,
  Paper,
  Radio,
  RadioGroup,
  TextField,
  Typography,
} from "@mui/material";
import { Controller, useForm } from "react-hook-form";
import { useRegistrarOrdem } from "./hooks/useRegistrarOrdem";
import { ATIVOS, FORM_VALUES_INICIAIS, ordemFormSchema } from "./schemas/ordemSchema";
import type { Ativo, Lado, OrdemFormValues } from "./schemas/ordemSchema";

function App() {
  const {
    control,
    register,
    handleSubmit,
    reset,
    formState: { errors },
  } = useForm<OrdemFormValues>({
    resolver: zodResolver(ordemFormSchema),
    defaultValues: FORM_VALUES_INICIAIS,
  });

  const registrarOrdem = useRegistrarOrdem();

  function onSubmit(valores: OrdemFormValues) {
    registrarOrdem.mutate(
      {
        ativo: valores.ativo as Ativo,
        lado: valores.lado as Lado,
        quantidade: Number(valores.quantidade),
        preco: Number(valores.preco),
      },
      {
        onSuccess: () => reset(FORM_VALUES_INICIAIS),
      },
    );
  }

  const resultado = registrarOrdem.data;

  return (
    <Container maxWidth="xs" sx={{ py: 6 }}>
      <Paper variant="outlined" sx={{ p: 4 }}>
        <Typography variant="h5" component="h1" gutterBottom>
          Registrar ordem
        </Typography>

        <Box component="form" onSubmit={handleSubmit(onSubmit)} noValidate sx={{ display: "flex", flexDirection: "column", gap: 3 }}>
          <Controller
            name="ativo"
            control={control}
            render={({ field }) => (
              <TextField
                {...field}
                select
                label="Ativo"
                error={!!errors.ativo}
                helperText={errors.ativo?.message}
              >
                <MenuItem value="">
                  <em>Selecione...</em>
                </MenuItem>
                {ATIVOS.map((ativo) => (
                  <MenuItem key={ativo} value={ativo}>
                    {ativo}
                  </MenuItem>
                ))}
              </TextField>
            )}
          />

          <Controller
            name="lado"
            control={control}
            render={({ field }) => (
              <FormControl error={!!errors.lado}>
                <FormLabel>Lado</FormLabel>
                <RadioGroup {...field} row>
                  <FormControlLabel value="C" control={<Radio />} label="Compra" />
                  <FormControlLabel value="V" control={<Radio />} label="Venda" />
                </RadioGroup>
                {errors.lado && <FormHelperText>{errors.lado.message}</FormHelperText>}
              </FormControl>
            )}
          />

          <TextField
            label="Quantidade"
            placeholder="Ex.: 1000"
            slotProps={{ htmlInput: { inputMode: "numeric" } }}
            error={!!errors.quantidade}
            helperText={errors.quantidade?.message}
            {...register("quantidade")}
          />

          <TextField
            label="Preço"
            placeholder="Ex.: 54.87"
            slotProps={{ htmlInput: { inputMode: "decimal" } }}
            error={!!errors.preco}
            helperText={errors.preco?.message}
            {...register("preco")}
          />

          <Button type="submit" variant="contained" disabled={registrarOrdem.isPending}>
            {registrarOrdem.isPending ? "Enviando..." : "Registrar ordem"}
          </Button>
        </Box>

        {registrarOrdem.isError && (
          <Alert severity="error" sx={{ mt: 3 }}>
            Não foi possível falar com a API. Verifique se ela está rodando.
          </Alert>
        )}

        {resultado && (
          <Alert severity={resultado.sucesso ? "success" : "error"} sx={{ mt: 3 }}>
            <strong>{resultado.sucesso ? "Ordem aceita" : "Ordem rejeitada"}</strong>
            <br />
            Exposição atual:{" "}
            {resultado.exposicao_atual.toLocaleString("pt-BR", {
              style: "currency",
              currency: "BRL",
            })}
            {resultado.msg_erro && (
              <>
                <br />
                {resultado.msg_erro}
              </>
            )}
          </Alert>
        )}
      </Paper>
    </Container>
  );
}

export default App;
