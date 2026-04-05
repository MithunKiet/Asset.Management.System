declare module 'ckeditor5-custom-build' {
  import ClassicEditorBase from '@ckeditor/ckeditor5-editor-classic/src/classiceditor';

  export default class ClassicEditor extends ClassicEditorBase {
    static builtinPlugins: any[];
    static defaultConfig: any;
    static create(element: HTMLElement | string, config?: any): Promise<ClassicEditor>;
  }
}
