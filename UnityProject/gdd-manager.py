#!/usr/bin/env python3
"""
GDD Cards Manager - Sistema de Gerenciamento de Cards para Desenvolvimento de Jogos
Soul Dust - 2026
"""

import json
import sys
from datetime import datetime
from pathlib import Path

class GDDCardsManager:
    def __init__(self, cards_file="gdd-cards.json"):
        self.cards_file = Path(cards_file)
        self.data = self.load_cards()

    def load_cards(self):
        """Carrega os dados dos cards do arquivo JSON"""
        if self.cards_file.exists():
            with open(self.cards_file, 'r', encoding='utf-8') as f:
                return json.load(f)
        else:
            print(f"❌ Arquivo {self.cards_file} não encontrado!")
            return None

    def save_cards(self):
        """Salva os dados dos cards no arquivo JSON"""
        self.data['metadata']['last_updated'] = datetime.now().isoformat()
        with open(self.cards_file, 'w', encoding='utf-8') as f:
            json.dump(self.data, f, indent=2, ensure_ascii=False)
        print("💾 Cards salvos com sucesso!")

    def get_card(self, card_id):
        """Retorna um card específico pelo ID"""
        for card in self.data['cards']:
            if card['id'] == card_id:
                return card
        return None

    def update_card_status(self, card_id, new_status):
        """Atualiza o status de um card"""
        card = self.get_card(card_id)
        if card:
            card['status'] = new_status
            card['updated_at'] = datetime.now().isoformat()
            self.save_cards()
            print(f"✅ Card {card_id} atualizado para {new_status}")
        else:
            print(f"❌ Card {card_id} não encontrado!")

    def start_card(self, card_id):
        """Inicia trabalho em um card"""
        self.update_card_status(card_id, "IN_PROGRESS")

    def complete_card(self, card_id):
        """Marca um card como concluído"""
        card = self.get_card(card_id)
        if card:
            # Marcar todas as tarefas como concluídas
            card['completed_tasks'] = card['tasks'].copy()
            self.update_card_status(card_id, "DONE")
        else:
            print(f"❌ Card {card_id} não encontrado!")

    def show_status(self):
        """Mostra status geral dos cards"""
        if not self.data:
            return

        print("🎮 SOUL DUST - GDD CARDS STATUS")
        print("=" * 50)

        # Status por fase
        phases = self.data['phases']
        for phase_key, phase_data in phases.items():
            cards_in_phase = phase_data['cards']
            completed = sum(1 for card_id in cards_in_phase
                          if self.get_card(card_id)['status'] == 'DONE')
            total = len(cards_in_phase)

            status_icon = "✅" if completed == total else "🚧" if completed > 0 else "📝"
            print(f"{status_icon} {phase_data['name']}: {completed}/{total} cards")

        print()

        # Cards por status
        status_counts = {}
        for card in self.data['cards']:
            status = card['status']
            status_counts[status] = status_counts.get(status, 0) + 1

        print("📊 CARDS POR STATUS:")
        for status, count in status_counts.items():
            icon = {
                'TODO': '📝',
                'IN_PROGRESS': '🚧',
                'DONE': '✅',
                'REVIEW': '🔄',
                'BLOCKED': '❌'
            }.get(status, '❓')
            print(f"  {icon} {status}: {count} cards")

        print()

        # Métricas gerais
        meta = self.data['metadata']
        total_cards = meta['total_cards']
        completed = meta['completed_cards']
        percentage = (completed / total_cards * 100) if total_cards > 0 else 0

        print("📈 MÉTRICAS GERAIS:")
        print(f"  Total de Cards: {total_cards}")
        print(f"  Cards Concluídos: {completed}")
        print(f"  Progresso: {percentage:.1f}%")
        print(f"  Tempo Estimado Total: {meta['total_estimate_hours']}h")
        print(f"  Tempo Gasto: {meta['spent_hours']}h")

    def show_card_details(self, card_id):
        """Mostra detalhes de um card específico"""
        card = self.get_card(card_id)
        if not card:
            print(f"❌ Card {card_id} não encontrado!")
            return

        print(f"🎴 CARD: {card['title']} ({card['id']})")
        print("=" * 50)
        print(f"📝 Descrição: {card['description']}")
        print(f"🏷️  Tipo: {card['type']}")
        print(f"📊 Status: {card['status']}")
        print(f"⭐ Prioridade: {card['priority']}")
        print(f"⏱️  Estimativa: {card['estimate_hours']}h")
        print(f"🕒 Gasto: {card['spent_hours']}h")

        if card['dependencies']:
            print(f"🔗 Dependências: {', '.join(card['dependencies'])}")

        print()
        print("📋 TAREFAS:")
        for i, task in enumerate(card['tasks'], 1):
            completed = task in card['completed_tasks']
            status = "✅" if completed else "⬜"
            print(f"  {status} {i}. {task}")

    def show_available_cards(self):
        """Mostra cards disponíveis para trabalho (sem dependências bloqueantes)"""
        print("🎯 CARDS DISPONÍVEIS PARA TRABALHO")
        print("=" * 50)

        available_cards = []
        for card in self.data['cards']:
            if card['status'] == 'TODO':
                # Verificar se todas as dependências estão concluídas
                deps_ok = True
                for dep_id in card['dependencies']:
                    dep_card = self.get_card(dep_id)
                    if dep_card and dep_card['status'] != 'DONE':
                        deps_ok = False
                        break

                if deps_ok:
                    available_cards.append(card)

        if not available_cards:
            print("📝 Nenhum card disponível no momento.")
            print("💡 Complete as dependências primeiro!")
            return

        for card in available_cards:
            priority_icon = {
                'CRITICAL': '🔴',
                'HIGH': '🟠',
                'MEDIUM': '🟡',
                'LOW': '🟢'
            }.get(card['priority'], '⚪')

            print(f"{priority_icon} {card['id']}: {card['title']}")
            print(f"      📝 {card['description']}")
            print(f"      ⏱️  {card['estimate_hours']}h - {card['type']}")
            print()

    def show_blocked_cards(self):
        """Mostra cards bloqueados por dependências"""
        print("❌ CARDS BLOQUEADOS")
        print("=" * 30)

        blocked_cards = []
        for card in self.data['cards']:
            if card['status'] == 'TODO' and card['dependencies']:
                for dep_id in card['dependencies']:
                    dep_card = self.get_card(dep_id)
                    if dep_card and dep_card['status'] != 'DONE':
                        blocked_cards.append((card, dep_id))
                        break

        if not blocked_cards:
            print("✅ Nenhum card bloqueado!")
            return

        for card, blocking_dep in blocked_cards:
            print(f"🔒 {card['id']}: {card['title']}")
            print(f"   Bloqueado por: {blocking_dep}")
            print()

    def generate_dashboard(self):
        """Gera dashboard em markdown com progresso atual"""
        if not self.data:
            return

        dashboard_path = Path("GDD-DASHBOARD.md")

        # Calcular métricas
        total_cards = len(self.data['cards'])
        completed_cards = sum(1 for card in self.data['cards'] if card['status'] == 'DONE')
        in_progress_cards = sum(1 for card in self.data['cards'] if card['status'] == 'IN_PROGRESS')
        todo_cards = sum(1 for card in self.data['cards'] if card['status'] == 'TODO')
        blocked_cards = sum(1 for card in self.data['cards'] if card['status'] == 'BLOCKED')

        total_estimate = sum(card['estimate_hours'] for card in self.data['cards'])
        spent_hours = sum(card['spent_hours'] for card in self.data['cards'])
        progress_percentage = (completed_cards / total_cards * 100) if total_cards > 0 else 0

        # Status das fases
        phases = self.data['phases']
        phase_progress = {}
        for phase_key, phase_data in phases.items():
            cards_in_phase = phase_data['cards']
            completed = sum(1 for card_id in cards_in_phase
                          if self.get_card(card_id)['status'] == 'DONE')
            total = len(cards_in_phase)
            percentage = (completed / total * 100) if total > 0 else 0
            phase_progress[phase_key] = {
                'completed': completed,
                'total': total,
                'percentage': percentage,
                'name': phase_data['name'],
                'estimate': sum(self.get_card(card_id)['estimate_hours'] for card_id in cards_in_phase)
            }

        # Cards disponíveis
        available_cards = []
        for card in self.data['cards']:
            if card['status'] == 'TODO':
                deps_ok = True
                for dep_id in card['dependencies']:
                    dep_card = self.get_card(dep_id)
                    if dep_card and dep_card['status'] != 'DONE':
                        deps_ok = False
                        break
                if deps_ok:
                    available_cards.append(card)

        # Gerar conteúdo do dashboard
        content = f"""# 📊 GDD Dashboard - Soul Dust

**Última Atualização**: {datetime.now().strftime('%d/%m/%Y %H:%M')}
**Status Geral**: {'🚀 Pronto para Lançamento' if progress_percentage == 100 else '🚧 Em Desenvolvimento' if progress_percentage > 0 else '📝 Planejamento'}

---

## 🎯 VISÃO GERAL DO PROGRESSO

### 📈 Métricas Principais
- **Progresso Total**: {progress_percentage:.1f}% ({completed_cards}/{total_cards} cards)
- **Tempo Estimado**: {total_estimate} horas
- **Tempo Gasto**: {spent_hours} horas
- **Velocidade Média**: {completed_cards} cards completados

### 📊 Status dos Cards
- ✅ **Concluídos**: {completed_cards} cards
- 🚧 **Em Progresso**: {in_progress_cards} cards
- 📝 **A Fazer**: {todo_cards} cards
- 🔄 **Em Revisão**: 0 cards
- ❌ **Bloqueados**: {blocked_cards} cards

---

## 📋 PROGRESSO POR FASE

"""

        # Adicionar progresso por fase
        for phase_key, progress in phase_progress.items():
            status_icon = "✅" if progress['percentage'] == 100 else "🚧" if progress['percentage'] > 0 else "📝"
            blocked_status = "🔒 Bloqueado" if progress['percentage'] == 0 and any(self.get_card(card_id)['dependencies'] for card_id in phases[phase_key]['cards']) else ""

            content += f"""### {status_icon} {progress['name']} {blocked_status}
**Status**: {'✅ Completo' if progress['percentage'] == 100 else '🚧 Em Progresso' if progress['percentage'] > 0 else '📝 Não Iniciado'}
**Progresso**: {progress['completed']}/{progress['total']} cards ({progress['percentage']:.1f}%)
**Tempo Estimado**: {progress['estimate']} horas

"""

            # Tabela de cards da fase
            content += "| Card | Título | Status | Prioridade | Estimativa |\n"
            content += "|------|--------|--------|------------|------------|\n"

            for card_id in phases[phase_key]['cards']:
                card = self.get_card(card_id)
                priority_icon = {'CRITICAL': '🔴', 'HIGH': '🟠', 'MEDIUM': '🟡', 'LOW': '🟢'}.get(card['priority'], '⚪')
                status_icon = {'TODO': '📝', 'IN_PROGRESS': '🚧', 'DONE': '✅', 'BLOCKED': '❌'}.get(card['status'], '❓')
                content += f"| {card['id']} | {card['title']} | {status_icon} {card['status'].replace('_', ' ')} | {priority_icon} {card['priority']} | {card['estimate_hours']}h |\n"

            content += "\n"

        # Próximos cards disponíveis
        if available_cards:
            content += "## 🎴 PRÓXIMOS CARDS PARA TRABALHAR\n\n"
            content += "### 🔥 Prioridade Máxima (Disponíveis Agora)\n"
            for i, card in enumerate(sorted(available_cards, key=lambda x: {'CRITICAL': 0, 'HIGH': 1, 'MEDIUM': 2, 'LOW': 3}[x['priority']]), 1):
                priority_icon = {'CRITICAL': '🔴', 'HIGH': '🟠', 'MEDIUM': '🟡', 'LOW': '🟢'}.get(card['priority'], '⚪')
                content += f"{i}. **{card['id']}**: {card['title']} ({card['estimate_hours']}h) - {card['description'][:50]}...\n"

            if available_cards:
                content += f"\n### 💡 Recomendação\n**Comece com {available_cards[0]['id']} ({available_cards[0]['title']})** - é a próxima prioridade!\n\n"

        # Gráficos de progresso
        content += "---\n\n## 📈 GRÁFICOS DE PROGRESSO\n\n"
        content += "### Progresso por Tipo de Card\n```\n"

        card_types = {}
        for card in self.data['cards']:
            card_type = card['type']
            if card_type not in card_types:
                card_types[card_type] = {'total': 0, 'done': 0}
            card_types[card_type]['total'] += 1
            if card['status'] == 'DONE':
                card_types[card_type]['done'] += 1

        for card_type, counts in card_types.items():
            percentage = (counts['done'] / counts['total'] * 100) if counts['total'] > 0 else 0
            bar = "█" * int(percentage / 10) + "░" * (10 - int(percentage / 10))
            content += f"{card_type.upper():<12}: {bar} {percentage:.0f}% ({counts['done']}/{counts['total']})\n"

        content += "```\n\n"

        # Próximas ações recomendadas
        content += "## 🎮 PRÓXIMAS AÇÕES RECOMENDADAS\n\n"
        if available_cards:
            content += "### Esta Sessão\n"
            content += "1. Execute: `python gdd-manager.py available`\n"
            content += "2. Escolha um card para trabalhar\n"
            content += f"3. Execute: `python gdd-manager.py start {available_cards[0]['id']}`\n"
            content += "4. Comece o desenvolvimento!\n\n"
        else:
            content += "### 🎉 Parabéns!\n"
            content += "Todos os cards disponíveis foram completados!\n"
            content += "Use `python gdd-manager.py status` para ver o progresso geral.\n\n"

        content += "### Dicas Gerais\n"
        content += "- **Foque na Qualidade**: Não rush para quantidade\n"
        content += "- **Documente Decisões**: Anote porquês das escolhas\n"
        content += "- **Teste Conceitos**: Valide ideias rapidamente\n"
        content += "- **Mantenha Simples**: Comece pequeno e expanda\n\n"

        content += "---\n\n"
        content += "**Dashboard gerado automaticamente pelo sistema GDD Cards**\n"
        content += "**Próxima atualização**: Após completar cards ou executar `python gdd-manager.py dashboard`\n"

        # Salvar dashboard
        with open(dashboard_path, 'w', encoding='utf-8') as f:
            f.write(content)

        print(f"📊 Dashboard atualizado em {dashboard_path}")
        print(f"🎯 Progresso atual: {progress_percentage:.1f}% ({completed_cards}/{total_cards} cards)")

def main():
    if len(sys.argv) < 2:
        print("Uso: python gdd-manager.py <comando> [parâmetros]")
        print()
        print("Comandos disponíveis:")
        print("  status              - Mostra status geral")
        print("  available           - Mostra cards disponíveis")
        print("  blocked             - Mostra cards bloqueados")
        print("  details <id>        - Mostra detalhes de um card")
        print("  start <id>          - Inicia trabalho em um card")
        print("  complete <id>       - Marca card como concluído")
        print("  dashboard           - Gera dashboard atualizado")
        return

    manager = GDDCardsManager()
    if not manager.data:
        return

    command = sys.argv[1]

    if command == "status":
        manager.show_status()

    elif command == "available":
        manager.show_available_cards()

    elif command == "blocked":
        manager.show_blocked_cards()

    elif command == "details" and len(sys.argv) > 2:
        manager.show_card_details(sys.argv[2])

    elif command == "start" and len(sys.argv) > 2:
        manager.start_card(sys.argv[2])

    elif command == "complete" and len(sys.argv) > 2:
        manager.complete_card(sys.argv[2])

    elif command == "dashboard":
        manager.generate_dashboard()

    else:
        print("❌ Comando inválido ou parâmetros insuficientes!")
        print("Use 'python gdd-manager.py' para ver ajuda")
    if len(sys.argv) < 2:
        print("Uso: python gdd-manager.py <comando> [parâmetros]")
        print()
        print("Comandos disponíveis:")
        print("  status              - Mostra status geral")
        print("  available           - Mostra cards disponíveis")
        print("  blocked             - Mostra cards bloqueados")
        print("  details <id>        - Mostra detalhes de um card")
        print("  start <id>          - Inicia trabalho em um card")
        print("  complete <id>       - Marca card como concluído")
        return

    manager = GDDCardsManager()
    if not manager.data:
        return

    command = sys.argv[1]

    if command == "status":
        manager.show_status()

    elif command == "available":
        manager.show_available_cards()

    elif command == "blocked":
        manager.show_blocked_cards()

    elif command == "details" and len(sys.argv) > 2:
        manager.show_card_details(sys.argv[2])

    elif command == "start" and len(sys.argv) > 2:
        manager.start_card(sys.argv[2])

    elif command == "complete" and len(sys.argv) > 2:
        manager.complete_card(sys.argv[2])

    elif command == "dashboard":
        manager.generate_dashboard()

    else:
        print("❌ Comando inválido ou parâmetros insuficientes!")
        print("Use 'python gdd-manager.py' para ver ajuda")

if __name__ == "__main__":
    main()