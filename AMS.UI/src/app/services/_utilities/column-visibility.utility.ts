import { faL } from "@fortawesome/free-solid-svg-icons";
import { DecodedToken } from "src/app/_metronic/layout/components/sidebar/sidebar-menu/sidebar-menu.component";
import { AuthService } from "src/app/modules/auth";
import { AuthModel } from "src/app/modules/auth/models/auth.model";
import { environment } from "src/environments/environment";

export class ColumnVisibility {
  private static readonly storageKey = `${environment.appVersion}-${environment.USERDATA_KEY}`;
  private static readonly allowedRoles = ['systemadmin', 'superadmin', 'admin'];

  static shouldHideActionsColumn(): boolean {
    try {
     
      const authJson = localStorage.getItem(this.storageKey);
      if (!authJson) return false;

      const auth = JSON.parse(authJson);
      const token = auth?.authToken;
      if (!token || token.split('.').length !== 3) return false;

      const payload = JSON.parse(atob(token.split('.')[1])); // JWT payload
      const role = payload?.role?.toLowerCase();
      return !this.allowedRoles.includes(role);
    } catch {
      return false;
    }
  }
}
