import { useQuery } from '@tanstack/react-query'
import { getAllScifiSkillsForCharacter } from '../api/scifiCharacterApi'

export function useScifiCharacterSkills(scifiCharacterId: number | undefined) {
    return useQuery({
        queryKey: ['scifiCharacterSkills', scifiCharacterId],
        queryFn: () => {
            if (scifiCharacterId === undefined) {
                throw new Error('scifiCharacterId is undefined')
            }
            return getAllScifiSkillsForCharacter(scifiCharacterId)
        },
        enabled: scifiCharacterId !== undefined,
    })
}