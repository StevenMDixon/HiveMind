import Dialog from "@mui/material/Dialog";
import DialogTitle from "@mui/material/DialogTitle";
import DialogContent from "@mui/material/DialogContent";
import Editor, { type OnMount } from '@monaco-editor/react';
import { useEffect, useRef } from "react";
import type * as monaco from 'monaco-editor';


interface ResultsPreviewDialogProps {
    open: boolean;
    onClose: () => void;
    jsonData: string
}

const ResultsPreviewDialog = ({ open, onClose, jsonData }: ResultsPreviewDialogProps) => {
    const editorRef = useRef<monaco.editor.IStandaloneCodeEditor | null>(null);

    const handleMount: OnMount = (editor) => {
        editorRef.current = editor;
    };

    useEffect(() => {
        const timer = setTimeout(() => {
        editorRef.current?.getAction('editor.action.formatDocument')?.run();
        }, 100);

        return () => clearTimeout(timer);
    }, [jsonData]);


    return (
    <Dialog onClose={onClose} open={open} maxWidth="lg" fullWidth>
      <DialogTitle>Results Preview</DialogTitle>
      <DialogContent>
       <Editor
                options={{ minimap: { enabled: false } }}
                height="800px"
                language="json"
                theme="vs-dark"
                value={jsonData}
                onChange={() => {}}
                onMount={handleMount}   
            />
      </DialogContent>
    </Dialog>
    );
}

export default ResultsPreviewDialog;