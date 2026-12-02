import { apiClient } from "../lib/apiClient";
import type { Ativo, Lado } from "../schemas/ordemSchema";

export interface RegistrarOrdemRequest {
  ativo: Ativo;
  lado: Lado;
  quantidade: number;
  preco: number;
}

export interface RegistrarOrdemResponse {
  sucesso: boolean;
  exposicao_atual: number;
  msg_erro: string | null;
}

export const ordemService = {
  async registrar(request: RegistrarOrdemRequest): Promise<RegistrarOrdemResponse> {
    const { data } = await apiClient.post<RegistrarOrdemResponse>("/ordens", request);
    return data;
  },
};
