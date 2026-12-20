import { useMutation, useQueryClient } from '@tanstack/react-query'
import {
  updateScifiCharacterHealth,
  fullHealScifiCharacter,
} from '../api/characterApi'

export function useUpdateScifiCharacterHealth() {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: ({
      scifiCharacterId,
      amount,
      damageType,
    }: {
      scifiCharacterId: number
      amount: number
      damageType?: 'Kinetic' | 'Melee' | 'Energy'
    }) => updateScifiCharacterHealth(scifiCharacterId, amount, damageType),

    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['scifiStats'] })
    },
  })
}

export function useFullHealScifiCharacter() {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: (scifiCharacterId: number) =>
      fullHealScifiCharacter(scifiCharacterId),

    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['scifiStats'] })
    },
  })
}
