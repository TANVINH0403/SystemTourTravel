import * as Dialog from '@radix-ui/react-dialog';
import { motion, AnimatePresence } from 'framer-motion';
import Button from '../Button/Button';
import { AlertTriangle, Info } from 'lucide-react';
import './ConfirmModal.css';

export default function ConfirmModal({ 
  isOpen, 
  onClose, 
  onConfirm, 
  title = 'Xác nhận', 
  message = 'Bạn có chắc chắn muốn thực hiện hành động này?',
  confirmText = 'Xác nhận',
  cancelText = 'Hủy',
  type = 'danger' // 'danger' | 'info'
}) {
  return (
    <Dialog.Root open={isOpen} onOpenChange={(open) => !open && onClose()}>
      <AnimatePresence>
        {isOpen && (
          <Dialog.Portal forceMount>
            <Dialog.Overlay asChild>
              <motion.div
                className="confirm-overlay"
                initial={{ opacity: 0 }}
                animate={{ opacity: 1 }}
                exit={{ opacity: 0 }}
              />
            </Dialog.Overlay>
            
            <Dialog.Content asChild>
              <motion.div
                className="confirm-content"
                initial={{ opacity: 0, scale: 0.95, x: "-50%", y: "-40%" }}
                animate={{ opacity: 1, scale: 1, x: "-50%", y: "-50%" }}
                exit={{ opacity: 0, scale: 0.95, x: "-50%", y: "-40%" }}
                transition={{ type: 'spring', damping: 25, stiffness: 300 }}
              >
                <div className="confirm-header">
                  <div className={`confirm-icon-box ${type}`}>
                    {type === 'danger' ? <AlertTriangle size={24} /> : <Info size={24} />}
                  </div>
                  <Dialog.Title className="confirm-title">{title}</Dialog.Title>
                </div>
                
                <Dialog.Description className="confirm-message">
                  {message}
                </Dialog.Description>
                
                <div className="confirm-actions">
                  <Button variant="secondary" onClick={onClose} type="button">
                    {cancelText}
                  </Button>
                  <Button variant={type === 'danger' ? 'danger' : 'primary'} onClick={() => {
                    onConfirm();
                    onClose();
                  }} type="button">
                    {confirmText}
                  </Button>
                </div>
              </motion.div>
            </Dialog.Content>
          </Dialog.Portal>
        )}
      </AnimatePresence>
    </Dialog.Root>
  );
}
