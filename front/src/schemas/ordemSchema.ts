import { z } from "zod";

export const ATIVOS = ["PETR4", "VALE3", "VIIA4"] as const;
export type Ativo = (typeof ATIVOS)[number];

export const LADOS = ["C", "V"] as const;
export type Lado = (typeof LADOS)[number];

const QUANTIDADE_MAXIMA = 99_999;
const PRECO_MAXIMO = 999.99;
const PRECO_REGEX = /^\d+(\.\d{1,2})?$/;

export const ordemFormSchema = z
  .object({
    ativo: z.string(),
    lado: z.string(),
    quantidade: z.string(),
    preco: z.string(),
  })
  .superRefine((valores, ctx) => {
    if (!valores.ativo) {
      ctx.addIssue({ code: "custom", path: ["ativo"], message: "Selecione um ativo." });
    }

    if (!valores.lado) {
      ctx.addIssue({ code: "custom", path: ["lado"], message: "Selecione o lado da ordem." });
    }

    const quantidadeTexto = valores.quantidade.trim();
    if (!quantidadeTexto) {
      ctx.addIssue({ code: "custom", path: ["quantidade"], message: "Informe a quantidade." });
    } else {
      const quantidade = Number(quantidadeTexto);
      if (!Number.isInteger(quantidade) || quantidade < 1 || quantidade > QUANTIDADE_MAXIMA) {
        ctx.addIssue({
          code: "custom",
          path: ["quantidade"],
          message: `A quantidade deve ser um número inteiro entre 1 e ${QUANTIDADE_MAXIMA.toLocaleString("pt-BR")}.`,
        });
      }
    }

    const precoTexto = valores.preco.trim();
    if (!precoTexto) {
      ctx.addIssue({ code: "custom", path: ["preco"], message: "Informe o preço." });
    } else if (!PRECO_REGEX.test(precoTexto)) {
      ctx.addIssue({
        code: "custom",
        path: ["preco"],
        message: "O preço deve ter no máximo duas casas decimais.",
      });
    } else {
      const preco = Number(precoTexto);
      if (preco <= 0) {
        ctx.addIssue({ code: "custom", path: ["preco"], message: "O preço deve ser maior que zero." });
      } else if (preco > PRECO_MAXIMO) {
        ctx.addIssue({
          code: "custom",
          path: ["preco"],
          message: `O preço não pode ser maior que ${PRECO_MAXIMO.toLocaleString("pt-BR", { minimumFractionDigits: 2 })}.`,
        });
      }
    }
  });

export type OrdemFormValues = z.infer<typeof ordemFormSchema>;

export const FORM_VALUES_INICIAIS: OrdemFormValues = {
  ativo: "",
  lado: "",
  quantidade: "",
  preco: "",
};
