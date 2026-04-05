export interface ModalConfig {
  id?: string; // optional 
  modalTitle: string;
  dismissButtonLabel?: string;
  closeButtonLabel?: string;
  size?: 'sm' | 'md' | 'lg' | 'xl' | 'modal-dialog modal-fullscreen-xxl-down';
  isDraggable?: boolean; // New: To enable or disable dragging
  isResizable?: boolean;
  isShowFooter?: boolean;
  shouldClose?(): Promise<boolean> | boolean;
  shouldDismiss?(): Promise<boolean> | boolean;
  onClose?(): Promise<boolean> | boolean;
  onDismiss?(): Promise<boolean> | boolean;
  disableCloseButton?(): boolean;
  disableDismissButton?(): boolean;
  hideCloseButton?(): boolean;
  hideDismissButton?(): boolean;
  hideCrossButton?(): boolean;
}
