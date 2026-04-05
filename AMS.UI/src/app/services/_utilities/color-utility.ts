export class ColorUtility {
  // static getConditionColor(condition: string): string {
  //   switch ((condition || '').toLowerCase()) {
  //     case 'working':
  //     case 'in used': return '#28a745';         // Green
  //     case 'damaged': return '#dc3545';         // Red
  //     case 'not working':
  //       case 'disposed': return '#ff6666';     // Light Red
  //            // Light Red
  //     case 'temporary': return '#795548';       // Brown
  //     case 'stolen': return '#343a40';          // Dark Gray
  //     case 'in store': return '#007bff';        // Blue
  //     case 'in used': return '#28a745';
  //     case 'in store': return '#007bff';        // Blue
  //     case 'used': return '#28a745';        // Green
  //     default: return '#6c757d';                // Default Gray
  //   }
  // }

  static getConditionColor(condition: string): string {
    switch ((condition || '').toLowerCase()) {
      case 'working':
        return '#0B6623';        // Evergreen Professional Green (Trust & Stability)

      case 'in used':
      case 'pending':

        return '#FFC107';        // Golden Yellow (Attention/Active - not too bright)

      case 'new stock':
        return '#2C6E49';        // Balanced Forest Green (Fresh Inventory)

      case 'damaged':
        return '#8B0000';        // Dark Crimson Red (Critical Damage)

      case 'disposal':
        return '#DC3545';        // Bootstrap Red (Archived/Inactive)

      case 'not working':
      case 'rejected':
        return '#C04000';        // Burnt Copper Red (Error/Inactive)

      case 'disposed':
        return '#4B0082';        // Imperial Indigo (Archive/Disposed)

      case 'temporary':
        return '#8D6E63';        // Soft Mocha Brown (Temporary)

      case 'stolen':
        return '#1C1C1C';        // True Black (Serious/Critical)

      case 'in store':
        return '#004085';        // Deep Navy Blue (Primary/Corporate)

      case 'draft':
        return '#6C757D';        // Muted Gray (Initial state - Draft)

      case 'submitted':
        return '#17A2B8';        // Teal / Info Blue (Submitted for review)

      case 'approved':
        return '#28A745';        // Classic Green (Success/Approved)

      case 'completed':
        return '#24d163ff';        // Classic Green (Success/Approved)

      case 'pouploded':
        return '#028120ff';        // Classic Green (Success/Approved)

      case 'n/a':
        return '#6C757D';

      default:
        return '#495057';        // Sophisticated Gray (Default/Neutral)
    }
  }



  static getConditionBadge(condition: string): string {
    const color = this.getConditionColor(condition);
    const text = condition || '';
    return `<span style="
        background-color: ${color};
        color: white;
        padding: 4px 10px;
        border-radius: 16px;
        font-size: 0.85rem;
        font-weight: 500;
        display: inline-block;
        line-height: 1.3;
        text-align: center;
        white-space: nowrap;
        vertical-align: middle;
        text-transform: capitalize;
        box-shadow: 0 1px 2px rgba(0,0,0,0.1);
        transition: opacity 0.15s ease;">
        ${text}
    </span>`;
  }
}