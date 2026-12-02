import { useMutation } from "@tanstack/react-query";
import { ordemService } from "../services/ordemService";

export function useRegistrarOrdem() {
  return useMutation({
    mutationFn: ordemService.registrar,
  });
}
