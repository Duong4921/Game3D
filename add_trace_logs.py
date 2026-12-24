import re

file_path = r'D:\UnityProjects\MiniCiv\Assets\Scripts\Core\CivUnit.cs'
with open(file_path, 'r', encoding='utf-8') as f:
    code = f.read()

# Add debug log to AttackSequence
old_attack_seq = '''              // Kim tra xem `A-ch cAn s`ng khA'ng tr>c khi tr mAu
              if (HasStateAuthority && enemy != null && enemy.Object != null)
              {
                  enemy.Rpc_TakeDamage(combatStrength, Runner.LocalPlayer);
                  Debug.Log($"<color=red>[Bạo lực]</color> {name} vừa chém {enemy.name} mất {combatStrength} HP!");
              }'''
new_attack_seq = '''              // Kiểm tra xem địch còn sống không trước khi trừ máu
              Debug.Log($"[CombatTrace] AttackSequence for {name}: HasStateAuthority={HasStateAuthority}, Enemy={enemy?.name}, Enemy.Object={enemy?.Object}");
              if (HasStateAuthority && enemy != null && enemy.Object != null)
              {
                  Debug.Log($"[CombatTrace] Calling Rpc_TakeDamage on {enemy.name} from {name}. Damage: {combatStrength}");
                  enemy.Rpc_TakeDamage(combatStrength, Runner.LocalPlayer);
                  Debug.Log($"<color=red>[Bạo lực]</color> {name} vừa chém {enemy.name} mất {combatStrength} HP!");
              }'''
code = code.replace(old_attack_seq, new_attack_seq)

# Add debug log to Rpc_TakeDamage
old_take_damage = '''        public void Rpc_TakeDamage(int damage, PlayerRef attackerRef)
        {
            currentHP -= damage;
            if (currentHP <= 0) Rpc_ConfirmKill(attackerRef);
            Rpc_PlayHitVisuals();
        }'''
new_take_damage = '''        public void Rpc_TakeDamage(int damage, PlayerRef attackerRef)
        {
            Debug.Log($"[CombatTrace] {name} Rpc_TakeDamage received! Damage={damage}, Old HP={currentHP}, Attacker={attackerRef}, HasStateAuthority={HasStateAuthority}");
            currentHP -= damage;
            Debug.Log($"[CombatTrace] {name} new HP={currentHP}");
            if (currentHP <= 0) Rpc_ConfirmKill(attackerRef);
            Rpc_PlayHitVisuals();
        }'''
code = code.replace(old_take_damage, new_take_damage)

with open(file_path, 'w', encoding='utf-8-sig') as f:
    f.write(code)

print('Added trace logs.')
