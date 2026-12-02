import { Container } from "@mui/material"
import type { Library } from '../types';
import type { EnumOptionsObj } from '@/utilities/types'; 

import CustomForm from '../../../components/CustomForm';
import { type CustomFormField } from '../../../components/FormFields';
import { useLibraryUpdateHook } from '../hooks/libraryHooks';

import { useNavigate } from "react-router-dom";


interface LibraryEditLayoutProps {
    library: Library
    libraryTypes: EnumOptionsObj
}

const LibraryEditLayout = ({ library, libraryTypes }: LibraryEditLayoutProps) => {
    const { mutateAsync: updateLibrary } = useLibraryUpdateHook();
    const navigate = useNavigate();

    const handleSaveLibrary = async (item: Library) => {
        try {
            await updateLibrary(item);
            navigate(-1);
        }
        catch (error) {
            console.error(error);
        }
    }

    console.log(libraryTypes, library.type)

    const fields = [
        { name: 'name', display: "Name", type: "Text", initialValue: library.name },
        { name: 'path', display: "Path", type: "Text", initialValue: library.path },
        { name: 'pathsToIgnore', display: "Paths To Ignore", type: "Text", initialValue: library.pathsToIgnore },
        { name: 'defaultTags', display: "Tags To Add to All Media Items", type: "Text", initialValue: library.defaultTags },
        { name: 'type', display: "Type", type: "Select", initialValue: library.type, options: libraryTypes },
    ] as CustomFormField[];

    return (
        <Container sx={{ mt: 5 }}>
            <CustomForm title="test" save={handleSaveLibrary} initialValue={library} fields={fields} />
        </Container>
    )
}

export default LibraryEditLayout;