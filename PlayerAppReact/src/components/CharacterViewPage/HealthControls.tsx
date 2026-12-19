import { useUpdateScifiCharacterHealth, useFullHealScifiCharacter } from '../../hooks/useHealth'
import { useState } from 'react'


/** Damage and healing controls for a Scifi character. */
export default function HealthControls({ scifiCharacterId }: { scifiCharacterId: number }) {
  const [damageType, setDamageType] = useState<'Kinetic' | 'Melee' | 'Energy'>('Kinetic')
  const [damageAmount, setDamageAmount] = useState<number | ''>('')
  const [healAmount, setHealAmount] = useState<number | ''>('')

  const updateHealth = useUpdateScifiCharacterHealth()
  const fullHeal = useFullHealScifiCharacter()
  const isPending = updateHealth.isPending || fullHeal.isPending
  const error = updateHealth.error ?? fullHeal.error

  const clampAmount = (value: number | '') => {
    if (value === '') return ''
    return Math.max(0, Math.floor(Number(value)) || 0)
  }

  const takeDamage = () => {
    const normalizedDamage = clampAmount(damageAmount)
    if (normalizedDamage === '' || normalizedDamage === 0) return

    updateHealth.mutate(
      {
        scifiCharacterId,
        amount: -normalizedDamage,
        damageType,
      },
      {
        onSuccess: () => setDamageAmount(''),
      }
    )
  }

  const heal = () => {
    const normalizedHeal = clampAmount(healAmount)
    if (normalizedHeal === '' || normalizedHeal === 0) return

    updateHealth.mutate(
      {
        scifiCharacterId,
        amount: normalizedHeal,
      },
      {
        onSuccess: () => setHealAmount(''),
      }
    )
  }

  return (
    <div className="flex flex-col gap-3">
      <div className="flex items-center gap-2">
        <input
          aria-label="Damage amount"
          type="number"
          min={0}
          step={1}
          value={damageAmount}
          onChange={event => setDamageAmount(event.target.value === '' ? '' : Number(event.target.value))}
          onBlur={() => setDamageAmount(clampAmount(damageAmount))}
          className="field-input min-w-0 flex-1"
        />
        <select
          aria-label="Damage type"
          value={damageType}
          onChange={event => setDamageType(event.target.value as typeof damageType)}
          className="field-input min-w-0 flex-1"
        >
          <option value="Kinetic">Kinetic</option>
          <option value="Melee">Melee</option>
          <option value="Energy">Energy</option>
        </select>
        <button
          type="button"
          onClick={takeDamage}
          disabled={isPending || damageAmount === '' || Number(damageAmount) === 0}
          className="btn btn-accent flex-1"
        >
          Take Damage
        </button>
      </div>

      <div className="flex items-center gap-2">
        <input
          aria-label="Heal amount"
          type="number"
          min={0}
          step={1}
          value={healAmount}
          onChange={event => setHealAmount(event.target.value === '' ? '' : Number(event.target.value))}
          onBlur={() => setHealAmount(clampAmount(healAmount))}
          className="field-input min-w-0 flex-1"
        />
        <button
          type="button"
          onClick={heal}
          disabled={isPending || healAmount === '' || Number(healAmount) === 0}
          className="btn btn-accent flex-1"
        >
          Heal
        </button>
        <button
          type="button"
          onClick={() => fullHeal.mutate(scifiCharacterId)}
          disabled={isPending}
          className="btn btn-neutral flex-1 border border-[var(--color-primary-60)]"
        >
          Full Heal
        </button>
      </div>

      {error && <p className="text-sm fg-muted">Failed to update health.</p>}
    </div>
  )
}
